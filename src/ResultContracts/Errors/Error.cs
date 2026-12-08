using System.Collections.ObjectModel;

namespace ResultContracts;

/// <summary>
/// Represents an immutable error with code, category, message, and optional details.
/// </summary>
public sealed class Error
{
    private readonly IReadOnlyDictionary<string, object?>? _details;
    private readonly IReadOnlyList<ValidationError>? _validationErrors;

    private Error(
        string code,
        ErrorCategory category,
        string message,
        IReadOnlyDictionary<string, object?>? details,
        IReadOnlyList<ValidationError>? validationErrors,
        string? correlationId)
    {
        Code = code;
        Category = category;
        Message = message;
        _details = details;
        _validationErrors = validationErrors;
        CorrelationId = correlationId;
    }

    /// <summary>
    /// Gets the stable machine-readable error code.
    /// </summary>
    public string Code { get; }

    /// <summary>
    /// Gets the error category.
    /// </summary>
    public ErrorCategory Category { get; }

    /// <summary>
    /// Gets the human-readable error message.
    /// </summary>
    public string Message { get; }

    /// <summary>
    /// Gets the optional structured error details.
    /// </summary>
    public IReadOnlyDictionary<string, object?>? Details => _details;

    /// <summary>
    /// Gets the optional validation errors.
    /// </summary>
    public IReadOnlyList<ValidationError>? ValidationErrors => _validationErrors;

    /// <summary>
    /// Gets the optional correlation identifier.
    /// </summary>
    public string? CorrelationId { get; }

    /// <summary>
    /// Creates an error with the specified code, category, and message.
    /// </summary>
    /// <param name="code">The stable machine-readable error code.</param>
    /// <param name="category">The error category.</param>
    /// <param name="message">The human-readable error message.</param>
    /// <returns>An Error instance.</returns>
    /// <exception cref="ArgumentException">Thrown when code or message is null, empty, or whitespace.</exception>
    /// <exception cref="ArgumentNullException">Thrown when category is null.</exception>
    public static Error Create(string code, ErrorCategory category, string message)
    {
        return Create(code, category, message, null, null, null);
    }

    /// <summary>
    /// Creates an error with the specified code, category, message, and optional details.
    /// </summary>
    /// <param name="code">The stable machine-readable error code.</param>
    /// <param name="category">The error category.</param>
    /// <param name="message">The human-readable error message.</param>
    /// <param name="details">Optional structured error details.</param>
    /// <param name="validationErrors">Optional validation errors.</param>
    /// <param name="correlationId">Optional correlation identifier.</param>
    /// <returns>An Error instance.</returns>
    /// <exception cref="ArgumentException">Thrown when code or message is null, empty, or whitespace.</exception>
    /// <exception cref="ArgumentNullException">Thrown when category is null.</exception>
    public static Error Create(
        string code,
        ErrorCategory category,
        string message,
        IReadOnlyDictionary<string, object?>? details = null,
        IReadOnlyList<ValidationError>? validationErrors = null,
        string? correlationId = null)
    {
        if (string.IsNullOrWhiteSpace(code))
        {
            throw new ArgumentException("Code cannot be null, empty, or whitespace.", nameof(code));
        }

        if (category is null)
        {
            throw new ArgumentNullException(nameof(category));
        }

        if (string.IsNullOrWhiteSpace(message))
        {
            throw new ArgumentException("Message cannot be null, empty, or whitespace.", nameof(message));
        }

        IReadOnlyDictionary<string, object?>? immutableDetails = null;
        if (details is not null)
        {
            ValidateDetails(details);
            var copiedDetails = new Dictionary<string, object?>();
            foreach (var kvp in details)
            {
                copiedDetails[kvp.Key] = DeepCopyDetailValue(kvp.Value);
            }
            immutableDetails = new ReadOnlyDictionary<string, object?>(copiedDetails);
        }

        IReadOnlyList<ValidationError>? immutableValidationErrors = null;
        if (validationErrors is not null)
        {
            immutableValidationErrors = new ReadOnlyCollection<ValidationError>(
                new List<ValidationError>(validationErrors));
        }

        return new Error(code, category, message, immutableDetails, immutableValidationErrors, correlationId);
    }

    private static void ValidateDetails(IReadOnlyDictionary<string, object?> details)
    {
        foreach (var kvp in details)
        {
            if (kvp.Value is not null)
            {
                ValidateDetailValue(kvp.Value, kvp.Key);
            }
        }
    }

    private static void ValidateDetailValue(object value, string key)
    {
        var type = value.GetType();

        if (value is string ||
            value is bool ||
            value is byte || value is sbyte ||
            value is short || value is ushort ||
            value is int || value is uint ||
            value is long || value is ulong ||
            value is float || value is double ||
            value is decimal)
        {
            return;
        }

        if (value is System.Collections.IEnumerable enumerable)
        {
            foreach (var item in enumerable)
            {
                if (item is not null)
                {
                    ValidateDetailValue(item, key);
                }
            }
            return;
        }

        throw new ArgumentException(
            $"Detail value for key '{key}' has unsupported type '{type.Name}'. " +
            "Supported types: null, string, bool, numeric primitives, and collections of supported types.",
            nameof(value));
    }

    private static object? DeepCopyDetailValue(object? value)
    {
        if (value is null)
        {
            return null;
        }

        // Primitives and strings are immutable
        if (value is string ||
            value is bool ||
            value is byte || value is sbyte ||
            value is short || value is ushort ||
            value is int || value is uint ||
            value is long || value is ulong ||
            value is float || value is double ||
            value is decimal)
        {
            return value;
        }

        // Deep copy collections
        if (value is System.Collections.IEnumerable enumerable)
        {
            var list = new List<object?>();
            foreach (var item in enumerable)
            {
                list.Add(DeepCopyDetailValue(item));
            }
            return list;
        }

        return value;
    }
}
