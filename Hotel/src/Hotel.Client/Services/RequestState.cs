namespace Hotel.Client.Services;

/// <summary>Хранит состояние выполнения запроса и сообщение для пользователя.</summary>
public sealed class RequestState
{
    public bool IsBusy { get; private set; }
    public string? Error { get; private set; }
    public string? Success { get; private set; }

    public async Task<bool> RunAsync(Func<Task> action, string? successMessage = null)
    {
        if (IsBusy)
            return false;

        Clear();
        IsBusy = true;

        try
        {
            await action();
            Success = successMessage;
            return true;
        }
        catch (ApiException exception)
        {
            Error = exception.Message;
            return false;
        }
        finally
        {
            IsBusy = false;
        }
    }

    public void Fail(string message)
    {
        Clear();
        Error = message;
    }

    public void Clear()
    {
        Error = null;
        Success = null;
    }
}
