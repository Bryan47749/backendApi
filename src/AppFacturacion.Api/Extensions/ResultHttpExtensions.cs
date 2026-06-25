using AppFacturacion.Application.Common.Models;

namespace AppFacturacion.Api.Extensions;

public static class ResultHttpExtensions
{
    public static IResult ToHttpResult(this Result result)
    {
        if (result.IsSuccess)
        {
            return Results.NoContent();
        }

        return MapFailure(result.Error);
    }

    public static IResult ToHttpResult<T>(this Result<T> result)
    {
        if (result.IsSuccess)
        {
            return Results.Ok(result.Value);
        }

        return MapFailure(result.Error);
    }

    private static IResult MapFailure(Error error)
    {
        var payload = new { error.Code, error.Message };

        if (error.Code.Contains("NotFound", StringComparison.OrdinalIgnoreCase))
        {
            return Results.NotFound(payload);
        }

        if (error.Code.Contains("Duplicad", StringComparison.OrdinalIgnoreCase) ||
            error.Code.Contains("Conflict", StringComparison.OrdinalIgnoreCase))
        {
            return Results.Conflict(payload);
        }

        return Results.BadRequest(payload);
    }
}
