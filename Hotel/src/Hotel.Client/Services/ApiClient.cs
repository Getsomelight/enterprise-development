using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Hotel.Client.Services;

/// <summary>Выполняет HTTP-запросы к Hotel.Api и преобразует ответы об ошибках в ApiException.</summary>
public sealed class ApiClient(HttpClient httpClient)
{
    private static readonly JsonSerializerOptions _jsonOptions = CreateJsonOptions();
    private readonly HttpClient _httpClient = httpClient;

    public async Task<T> GetAsync<T>(string path)
    {
        using var response = await SendAsync(HttpMethod.Get, path);

        try
        {
            return await response.Content.ReadFromJsonAsync<T>(_jsonOptions)
                ?? throw new ApiException("Сервер вернул пустой ответ.", response.StatusCode);
        }
        catch (JsonException exception)
        {
            throw new ApiException("Сервер вернул некорректный JSON.", response.StatusCode, exception);
        }
        catch (NotSupportedException exception)
        {
            throw new ApiException(
                "Сервер вернул ответ в неподдерживаемом формате. Ожидался JSON.",
                response.StatusCode,
                exception);
        }
    }

    public async Task PostAsync<T>(string path, T data)
    {
        using var response = await SendAsync(HttpMethod.Post, path, JsonContent.Create(data, options: _jsonOptions));
    }

    public async Task PutAsync<T>(string path, T data)
    {
        using var response = await SendAsync(HttpMethod.Put, path, JsonContent.Create(data, options: _jsonOptions));
    }

    public async Task DeleteAsync(string path)
    {
        using var response = await SendAsync(HttpMethod.Delete, path);
    }

    private async Task<HttpResponseMessage> SendAsync(
        HttpMethod method,
        string path,
        HttpContent? content = null)
    {
        using var request = new HttpRequestMessage(method, path) { Content = content };

        HttpResponseMessage response;
        try
        {
            response = await _httpClient.SendAsync(request);
        }
        catch (HttpRequestException exception)
        {
            throw new ApiException(
                "Не удалось связаться с Hotel.Api. Проверьте запуск API и доступность его HTTPS-адреса.",
                innerException: exception);
        }
        catch (OperationCanceledException exception)
        {
            throw new ApiException("Запрос не был завершён вовремя. Повторите попытку.", innerException: exception);
        }

        if (response.IsSuccessStatusCode)
            return response;

        using (response)
            throw new ApiException(await ReadErrorAsync(response), response.StatusCode);
    }

    private static async Task<string> ReadErrorAsync(HttpResponseMessage response)
    {
        if (response.StatusCode == HttpStatusCode.NotFound)
            return "Запись не найдена.";

        var defaultMessage = $"Сервер вернул ошибку (код {(int)response.StatusCode}).";
        ApiProblem? problem;

        try
        {
            problem = await response.Content.ReadFromJsonAsync<ApiProblem>(_jsonOptions);
        }
        catch (JsonException)
        {
            return $"{defaultMessage} Не удалось прочитать JSON с описанием ошибки.";
        }
        catch (NotSupportedException)
        {
            return $"{defaultMessage} Ответ сервера имеет неподдерживаемый формат.";
        }

        if (problem?.Errors is { Count: > 0 } errors)
        {
            var messages = errors.Values.SelectMany(value => value).Distinct();
            return string.Join(" ", messages);
        }

        var message = string.Join(" ", new[] { problem?.Title, problem?.Detail }
            .Where(value => !string.IsNullOrWhiteSpace(value)));

        return message.Length > 0 ? message : defaultMessage;
    }

    private static JsonSerializerOptions CreateJsonOptions()
    {
        var options = new JsonSerializerOptions(JsonSerializerDefaults.Web);
        options.Converters.Add(new JsonStringEnumConverter());
        return options;
    }
}
