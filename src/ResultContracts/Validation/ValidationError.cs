namespace ResultContracts;

/// <summary>
/// Represents an immutable field-level validation error.
/// </summary>
public sealed class ValidationError
{
    /// <summary>
    /// Initializes a new instance of the ValidationError class.
    /// </summary>
    /// <param name="field">The field or property path.</param>
    /// <param name="code">The stable error code.</param>
    /// <param name="message">The human-readable message.</param>
    /// <exception cref="ArgumentException">Thrown when any required parameter is null, empty, or whitespace.</exception>
    public ValidationError(string field, string code, string message)
    {
        if (string.IsNullOrWhiteSpace(field))
        {
            throw new ArgumentException("Field cannot be null, empty, or whitespace.", nameof(field));
        }

        if (string.IsNullOrWhiteSpace(code))
        {
            throw new ArgumentException("Code cannot be null, empty, or whitespace.", nameof(code));
        }

        if (string.IsNullOrWhiteSpace(message))
        {
            throw new ArgumentException("Message cannot be null, empty, or whitespace.", nameof(message));
        }

        Field = field;
        Code = code;
        Message = message;
    }

    /// <summary>
    /// Gets the field or property path.
    /// </summary>
    public string Field { get; }

    /// <summary>
    /// Gets the stable error code.
    /// </summary>
    public string Code { get; }

    /// <summary>
    /// Gets the human-readable message.
    /// </summary>
    public string Message { get; }
}
