using Microsoft.AspNetCore.Http;

namespace ResultContracts.AspNetCore;

/// <summary>
/// Configuration options for mapping ResultContracts to HTTP responses.
/// </summary>
public sealed class ResultMappingOptions
{
    private readonly Dictionary<string, int> _errorCodeMappings = new();
    private readonly Dictionary<string, int> _categoryMappings = new();

    /// <summary>
    /// Initializes a new instance of the ResultMappingOptions class with default mappings.
    /// </summary>
    public ResultMappingOptions()
    {
        // Default category mappings
        _categoryMappings["validation"] = StatusCodes.Status400BadRequest;
        _categoryMappings["not_found"] = StatusCodes.Status404NotFound;
        _categoryMappings["conflict"] = StatusCodes.Status409Conflict;
        _categoryMappings["unauthorized"] = StatusCodes.Status401Unauthorized;
        _categoryMappings["forbidden"] = StatusCodes.Status403Forbidden;
        _categoryMappings["duplicate_request"] = StatusCodes.Status409Conflict;
        _categoryMappings["business_rule_violation"] = StatusCodes.Status422UnprocessableEntity;
        _categoryMappings["precondition_failed"] = StatusCodes.Status412PreconditionFailed;
        _categoryMappings["rate_limited"] = StatusCodes.Status429TooManyRequests;
        _categoryMappings["dependency_unavailable"] = StatusCodes.Status503ServiceUnavailable;
        _categoryMappings["timeout"] = StatusCodes.Status503ServiceUnavailable;
        _categoryMappings["temporary_failure"] = StatusCodes.Status503ServiceUnavailable;
        _categoryMappings["permanent_failure"] = StatusCodes.Status500InternalServerError;
        _categoryMappings["unclassified"] = StatusCodes.Status500InternalServerError;

        FallbackStatusCode = StatusCodes.Status500InternalServerError;
    }

    /// <summary>
    /// Gets or sets the fallback status code for unmapped categories.
    /// </summary>
    public int FallbackStatusCode { get; set; }

    /// <summary>
    /// Gets or sets whether to expose structured error details in HTTP responses.
    /// </summary>
    public bool ExposeStructuredDetails { get; set; }

    /// <summary>
    /// Gets or sets whether to use safe generic messages for 5xx errors.
    /// </summary>
    public bool UseSafeServerErrorMessages { get; set; } = true;

    /// <summary>
    /// Maps a specific error code to an HTTP status code.
    /// </summary>
    /// <param name="errorCode">The error code.</param>
    /// <param name="statusCode">The HTTP status code.</param>
    /// <exception cref="ArgumentException">Thrown when errorCode is null, empty, or whitespace.</exception>
    /// <exception cref="ArgumentOutOfRangeException">Thrown when statusCode indicates success (2xx).</exception>
    public void MapErrorCode(string errorCode, int statusCode)
    {
        if (string.IsNullOrWhiteSpace(errorCode))
        {
            throw new ArgumentException("Error code cannot be null, empty, or whitespace.", nameof(errorCode));
        }

        if (statusCode >= 200 && statusCode < 300)
        {
            throw new ArgumentOutOfRangeException(nameof(statusCode), "Status code cannot be a success code (2xx).");
        }

        _errorCodeMappings[errorCode] = statusCode;
    }

    /// <summary>
    /// Maps an error category to an HTTP status code.
    /// </summary>
    /// <param name="category">The error category value.</param>
    /// <param name="statusCode">The HTTP status code.</param>
    /// <exception cref="ArgumentException">Thrown when category is null, empty, or whitespace.</exception>
    /// <exception cref="ArgumentOutOfRangeException">Thrown when statusCode indicates success (2xx).</exception>
    public void MapCategory(string category, int statusCode)
    {
        if (string.IsNullOrWhiteSpace(category))
        {
            throw new ArgumentException("Category cannot be null, empty, or whitespace.", nameof(category));
        }

        if (statusCode >= 200 && statusCode < 300)
        {
            throw new ArgumentOutOfRangeException(nameof(statusCode), "Status code cannot be a success code (2xx).");
        }

        _categoryMappings[category] = statusCode;
    }

    /// <summary>
    /// Gets the HTTP status code for the specified error.
    /// </summary>
    /// <param name="error">The error.</param>
    /// <returns>The mapped HTTP status code.</returns>
    public int GetStatusCode(Error error)
    {
        if (error is null)
        {
            throw new ArgumentNullException(nameof(error));
        }

        // 1. Check error code mapping
        if (_errorCodeMappings.TryGetValue(error.Code, out var errorCodeStatus))
        {
            return errorCodeStatus;
        }

        // 2. Check category mapping
        if (_categoryMappings.TryGetValue(error.Category.Value, out var categoryStatus))
        {
            return categoryStatus;
        }

        // 3. Use fallback
        return FallbackStatusCode;
    }
}
