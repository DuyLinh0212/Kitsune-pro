using Kitsune.Domain.Common;
using Microsoft.AspNetCore.Mvc;

namespace Kitsune.Api.Endpoints;

public static class ApiResultMapper
{
    public static IResult ToHttpResult(this Result result)
    {
        if (result.IsSuccess)
        {
            return TypedResults.NoContent();
        }

        return MapErrorToProblem(result.Error);
    }

    public static IResult ToHttpResult<TValue>(this Result<TValue> result)
    {
        if (result.IsSuccess)
        {
            return TypedResults.Ok(result.Value);
        }

        return MapErrorToProblem(result.Error);
    }

    public static IResult ToCreatedHttpResult<TValue>(this Result<TValue> result, string location)
    {
        if (result.IsSuccess)
        {
            return TypedResults.Created(location, result.Value);
        }

        return MapErrorToProblem(result.Error);
    }

    private static IResult MapErrorToProblem(Error error)
    {
        var statusCode = ResolveHttpStatusCode(error.Code);
        var problem = new ProblemDetails
        {
            Status = statusCode,
            Title = error.Code,
            Detail = error.Message
        };

        return TypedResults.Problem(problem);
    }

    private static int ResolveHttpStatusCode(string errorCode)
    {
        if (errorCode.EndsWith(".NotFound", StringComparison.OrdinalIgnoreCase))
        {
            return StatusCodes.Status404NotFound;
        }

        if (errorCode.EndsWith(".Conflict", StringComparison.OrdinalIgnoreCase) ||
            errorCode.EndsWith(".Duplicate", StringComparison.OrdinalIgnoreCase))
        {
            return StatusCodes.Status409Conflict;
        }

        if (errorCode.StartsWith("Auth.", StringComparison.OrdinalIgnoreCase) ||
            errorCode.EndsWith(".Unauthorized", StringComparison.OrdinalIgnoreCase))
        {
            return StatusCodes.Status401Unauthorized;
        }

        if (errorCode.EndsWith(".Forbidden", StringComparison.OrdinalIgnoreCase))
        {
            return StatusCodes.Status403Forbidden;
        }

        return StatusCodes.Status400BadRequest;
    }
}
