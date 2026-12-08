namespace ResultContracts;

/// <summary>
/// Represents an immutable, validated error category.
/// </summary>
public sealed class ErrorCategory : IEquatable<ErrorCategory>
{
    private readonly string _value;

    private ErrorCategory(string value)
    {
        _value = value;
    }

    /// <summary>
    /// Creates an error category with the specified identifier.
    /// </summary>
    /// <param name="value">The category identifier.</param>
    /// <returns>An ErrorCategory instance.</returns>
    /// <exception cref="ArgumentException">Thrown when value is null, empty, or whitespace.</exception>
    public static ErrorCategory Create(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            throw new ArgumentException("Category value cannot be null, empty, or whitespace.", nameof(value));
        }

        return new ErrorCategory(value);
    }

    /// <summary>
    /// Gets the category identifier.
    /// </summary>
    public string Value => _value;

    /// <inheritdoc/>
    public bool Equals(ErrorCategory? other)
    {
        if (other is null) return false;
        if (ReferenceEquals(this, other)) return true;
        return string.Equals(_value, other._value, StringComparison.Ordinal);
    }

    /// <inheritdoc/>
    public override bool Equals(object? obj) => obj is ErrorCategory other && Equals(other);

    /// <inheritdoc/>
    public override int GetHashCode() => StringComparer.Ordinal.GetHashCode(_value);

    /// <inheritdoc/>
    public override string ToString() => _value;

    /// <summary>
    /// Determines whether two ErrorCategory instances are equal.
    /// </summary>
    public static bool operator ==(ErrorCategory? left, ErrorCategory? right)
    {
        if (left is null) return right is null;
        return left.Equals(right);
    }

    /// <summary>
    /// Determines whether two ErrorCategory instances are not equal.
    /// </summary>
    public static bool operator !=(ErrorCategory? left, ErrorCategory? right) => !(left == right);
}
