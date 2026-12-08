using System.Diagnostics.CodeAnalysis;

namespace ResultContracts;

/// <summary>
/// Represents the result of an operation that does not return a value.
/// </summary>
public sealed class Result
{
    private readonly Error? _error;

    private Result(bool isSuccess, Error? error)
    {
        IsSuccess = isSuccess;
        _error = error;
    }

    /// <summary>
    /// Gets a value indicating whether the operation succeeded.
    /// </summary>
    [MemberNotNullWhen(false, nameof(Error))]
    public bool IsSuccess { get; }

    /// <summary>
    /// Gets a value indicating whether the operation failed.
    /// </summary>
    [MemberNotNullWhen(true, nameof(Error))]
    public bool IsFailure => !IsSuccess;

    /// <summary>
    /// Gets the error if the operation failed.
    /// </summary>
    /// <exception cref="InvalidOperationException">Thrown when accessing Error on a successful result.</exception>
    public Error Error
    {
        get
        {
            if (IsSuccess)
            {
                throw new InvalidOperationException("Cannot access Error on a successful result.");
            }
            return _error!;
        }
    }

    /// <summary>
    /// Creates a successful result.
    /// </summary>
    /// <returns>A successful Result.</returns>
    public static Result Success()
    {
        return new Result(true, null);
    }

    /// <summary>
    /// Creates a failed result with the specified error.
    /// </summary>
    /// <param name="error">The error.</param>
    /// <returns>A failed Result.</returns>
    /// <exception cref="ArgumentNullException">Thrown when error is null.</exception>
    public static Result Failure(Error error)
    {
        if (error is null)
        {
            throw new ArgumentNullException(nameof(error));
        }

        return new Result(false, error);
    }

    /// <summary>
    /// Attempts to get the error if the operation failed.
    /// </summary>
    /// <param name="error">The error if the operation failed; otherwise, null.</param>
    /// <returns>True if the operation failed; otherwise, false.</returns>
    public bool TryGetError([NotNullWhen(true)] out Error? error)
    {
        error = _error;
        return IsFailure;
    }
}
