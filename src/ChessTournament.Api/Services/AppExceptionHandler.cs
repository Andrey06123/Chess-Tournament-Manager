using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ChessTournament.Api.Services;

public class AppExceptionHandler : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(HttpContext context, Exception exception, CancellationToken ct)
    {
        var (status, message) = exception switch
        {
            AppException e => (e.StatusCode, e.Message),
            // e.g. two people generating pairings at the same moment
            DbUpdateException => (409, "The tournament was changed in the meantime. Reload and try again."),
            _ => (0, "")
        };

        if (status == 0)
            return false;

        context.Response.StatusCode = status;
        await context.Response.WriteAsJsonAsync(new ProblemDetails { Status = status, Detail = message }, ct);
        return true;
    }
}
