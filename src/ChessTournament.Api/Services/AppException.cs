namespace ChessTournament.Api.Services;

public class AppException(int statusCode, string message) : Exception(message)
{
    public int StatusCode { get; } = statusCode;

    public static AppException NotFound(string what) => new(404, $"{what} not found.");
    public static AppException Conflict(string message) => new(409, message);
}
