using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace ResultContracts.AspNetCore;

/// <summary>
/// Factory for creating ProblemDetails from Error instances.
/// </summary>
public sealed class ProblemDetailsFactory
{
    private readonly ResultMappingOptions _options;

    /// <summary>
    /// Initializes a new instance of the ProblemDetailsFactory class.
    /// </summary>
    /// <param name="options">The result mapping options.</param>
    public ProblemDetailsFactory(ResultMappingOptions options)
    {
        _options = options ?? throw new ArgumentNullException(nameof(options));
    }

    /// <summary>
    /// Creates ProblemDetails from an error.
    /// </summary>
    /// <param name="error">The error.</param>
    /// <param name="httpContext">The HTTP context.</param>
    /// <returns>A ProblemDetails instance.</returns>
    public ProblemDetails CreateProblemDetails(Error error, HttpContext httpContext)
    {
        if (error is null)
        {
            throw new ArgumentNullException(nameof(error));
        }

        var statusCode = _options.GetStatusCode(error);
        var isServerError = statusCode >= 500;

        ProblemDetails problemDetails;

        if (error.Category == ErrorCategories.Validation && error.ValidationErrors is not null)
        {
            problemDetails = CreateValidationProblemDetails(error, statusCode, httpContext);
        }
        else
        {
            problemDetails = new ProblemDetails
            {
                Status = statusCode,
                Title = GetTitle(statusCode),
                Detail = isServerError && _options.UseSafeServerErrorMessages
                    ? "An error occurred while processing your request."
                    : error.Message,
                Instance = httpContext.Request.Path
            };
        }

        // Add extensions
        problemDetails.Extensions["errorCode"] = error.Code;
        problemDetails.Extensions["category"] = error.Category.Value;

        if (!string.IsNullOrWhiteSpace(error.CorrelationId))
        {
            problemDetails.Extensions["correlationId"] = error.CorrelationId;
        }

        if (_options.ExposeStructuredDetails && error.Details is not null)
        {
            problemDetails.Extensions["details"] = error.Details;
        }

        return problemDetails;
    }

    private ValidationProblemDetails CreateValidationProblemDetails(Error error, int statusCode, HttpContext httpContext)
    {
        var isServerError = statusCode >= 500;

        var validationProblemDetails = new ValidationProblemDetails
        {
            Status = statusCode,
            Title = "One or more validation errors occurred.",
            Detail = isServerError && _options.UseSafeServerErrorMessages
                ? "An error occurred while processing your request."
                : error.Message,
            Instance = httpContext.Request.Path
        };

        if (error.ValidationErrors is not null)
        {
            var errorsByField = new Dictionary<string, List<string>>();

            foreach (var validationError in error.ValidationErrors)
            {
                if (!errorsByField.ContainsKey(validationError.Field))
                {
                    errorsByField[validationError.Field] = new List<string>();
                }

                var message = isServerError && _options.UseSafeServerErrorMessages
                    ? "Validation failed."
                    : validationError.Message;

                errorsByField[validationError.Field].Add(message);
            }

            foreach (var kvp in errorsByField)
            {
                validationProblemDetails.Errors[kvp.Key] = kvp.Value.ToArray();
            }
        }

        return validationProblemDetails;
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
