using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace ResultContracts.AspNetCore;

/// <summary>
/// Extension methods for mapping Result and Result&lt;T&gt; to HTTP responses.
/// </summary>
public static class ResultMappingExtensions
{
    /// <summary>
    /// Converts a Result to an ActionResult for MVC controllers.
    /// </summary>
    /// <param name="result">The result to convert.</param>
    /// <param name="options">Optional mapping options.</param>
    /// <returns>An ActionResult representing the result.</returns>
    public static ActionResult ToActionResult(this Result result, ResultMappingOptions? options = null)
    {
        if (result is null)
        {
            throw new ArgumentNullException(nameof(result));
        }

        if (result.IsSuccess)
        {
            return new NoContentResult();
        }

        return CreateProblemActionResult(result.Error, options);
    }

    /// <summary>
    /// Converts a Result&lt;T&gt; to an ActionResult&lt;T&gt; for MVC controllers.
    /// </summary>
    /// <typeparam name="T">The value type.</typeparam>
    /// <param name="result">The result to convert.</param>
    /// <param name="options">Optional mapping options.</param>
    /// <returns>An ActionResult&lt;T&gt; representing the result.</returns>
    public static ActionResult<T> ToActionResult<T>(this Result<T> result, ResultMappingOptions? options = null)
    {
        if (result is null)
        {
            throw new ArgumentNullException(nameof(result));
        }

        if (result.IsSuccess)
        {
            return new OkObjectResult(result.Value);
        }

        return CreateProblemActionResult(result.Error, options);
    }

    /// <summary>
    /// Converts a Result&lt;T&gt; to an ActionResult&lt;T&gt; with a Created response for MVC controllers.
    /// </summary>
    /// <typeparam name="T">The value type.</typeparam>
    /// <param name="result">The result to convert.</param>
    /// <param name="uri">The URI of the created resource.</param>
    /// <param name="options">Optional mapping options.</param>
    /// <returns>An ActionResult&lt;T&gt; representing the result.</returns>
    public static ActionResult<T> ToCreatedActionResult<T>(this Result<T> result, string uri, ResultMappingOptions? options = null)
    {
        if (result is null)
        {
            throw new ArgumentNullException(nameof(result));
        }

        if (result.IsSuccess)
        {
            return new CreatedResult(uri, result.Value);
        }

        return CreateProblemActionResult(result.Error, options);
    }

    /// <summary>
    /// Converts a Result to an IResult with HttpContext for Minimal APIs.
    /// </summary>
    /// <param name="result">The result to convert.</param>
    /// <param name="httpContext">The HTTP context.</param>
    /// <param name="options">Optional mapping options.</param>
    /// <returns>An IResult representing the result.</returns>
    public static IResult ToHttpResult(this Result result, HttpContext httpContext, ResultMappingOptions? options = null)
    {
        if (result is null)
        {
            throw new ArgumentNullException(nameof(result));
        }

        if (httpContext is null)
        {
            throw new ArgumentNullException(nameof(httpContext));
        }

        if (result.IsSuccess)
        {
            return Results.NoContent();
        }

        return CreateProblemResult(result.Error, httpContext, options);
    }

    /// <summary>
    /// Converts a Result&lt;T&gt; to an IResult with HttpContext for Minimal APIs.
    /// </summary>
    /// <typeparam name="T">The value type.</typeparam>
    /// <param name="result">The result to convert.</param>
    /// <param name="httpContext">The HTTP context.</param>
    /// <param name="options">Optional mapping options.</param>
    /// <returns>An IResult representing the result.</returns>
    public static IResult ToHttpResult<T>(this Result<T> result, HttpContext httpContext, ResultMappingOptions? options = null)
    {
        if (result is null)
        {
            throw new ArgumentNullException(nameof(result));
        }

        if (httpContext is null)
        {
            throw new ArgumentNullException(nameof(httpContext));
        }

        if (result.IsSuccess)
        {
            return Results.Ok(result.Value);
        }

        return CreateProblemResult(result.Error, httpContext, options);
    }

    private static IResult CreateProblemResult(Error error, HttpContext httpContext, ResultMappingOptions? options)
    {
        options ??= new ResultMappingOptions();
        var statusCode = options.GetStatusCode(error);

        var problemDetails = new ProblemDetailsFactory(options)
            .CreateProblemDetails(error, httpContext);

        return Results.Problem(problemDetails);
    }

    private static ActionResult CreateProblemActionResult(Error error, ResultMappingOptions? options)
    {
        options ??= new ResultMappingOptions();
        var statusCode = options.GetStatusCode(error);

        // For controller actions, create a simplified ProblemDetails without HttpContext
        var problemDetails = CreateSimpleProblemDetails(error, statusCode, options);

        return new ObjectResult(problemDetails)
        {
            StatusCode = statusCode
        };
    }

    private static ProblemDetails CreateSimpleProblemDetails(Error error, int statusCode, ResultMappingOptions options)
    {
        var isServerError = statusCode >= 500;

        ProblemDetails problemDetails;

        if (error.Category == ErrorCategories.Validation && error.ValidationErrors is not null)
        {
            var validationProblemDetails = new ValidationProblemDetails
            {
                Status = statusCode,
                Title = "One or more validation errors occurred.",
                Detail = isServerError && options.UseSafeServerErrorMessages
                    ? "An error occurred while processing your request."
                    : error.Message
            };

            var errorsByField = new Dictionary<string, List<string>>();

            foreach (var validationError in error.ValidationErrors)
            {
                if (!errorsByField.ContainsKey(validationError.Field))
                {
                    errorsByField[validationError.Field] = new List<string>();
                }

                var message = isServerError && options.UseSafeServerErrorMessages
                    ? "Validation failed."
                    : validationError.Message;

                errorsByField[validationError.Field].Add(message);
            }

            foreach (var kvp in errorsByField)
            {
                validationProblemDetails.Errors[kvp.Key] = kvp.Value.ToArray();
            }

            problemDetails = validationProblemDetails;
        }
        else
        {
            problemDetails = new ProblemDetails
            {
                Status = statusCode,
                Title = GetTitle(statusCode),
                Detail = isServerError && options.UseSafeServerErrorMessages
                    ? "An error occurred while processing your request."
                    : error.Message
            };
        }

        problemDetails.Extensions["errorCode"] = error.Code;
        problemDetails.Extensions["category"] = error.Category.Value;

        if (!string.IsNullOrWhiteSpace(error.CorrelationId))
        {
            problemDetails.Extensions["correlationId"] = error.CorrelationId;
        }

        if (options.ExposeStructuredDetails && error.Details is not null)
        {
            problemDetails.Extensions["details"] = error.Details;
        }

        return problemDetails;
    }

    private static string GetTitle(int statusCode)
    {
        return statusCode switch
        {
            400 => "Bad Request",
            401 => "Unauthorized",
            403 => "Forbidden",
            404 => "Not Found",
            409 => "Conflict",
            412 => "Precondition Failed",
            422 => "Unprocessable Entity",
            429 => "Too Many Requests",
            500 => "Internal Server Error",
            503 => "Service Unavailable",
            _ => "Error"
        };
    }
}
