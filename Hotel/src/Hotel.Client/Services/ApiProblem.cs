namespace Hotel.Client.Services;

/// <summary>Минимальная модель стандартного ответа ProblemDetails от API.</summary>
public sealed class ApiProblem
{
    public string? Title { get; set; }
    public string? Detail { get; set; }
    public Dictionary<string, string[]>? Errors { get; set; }
}
