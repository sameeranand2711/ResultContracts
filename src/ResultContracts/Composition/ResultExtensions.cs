namespace ResultContracts;

/// <summary>
/// Provides composition methods for Result and Result&lt;T&gt;.
/// </summary>
public static class ResultExtensions
{
    /// <summary>
    /// Maps the value of a successful result using the specified function.
    /// </summary>
    /// <typeparam name="TIn">The input value type.</typeparam>
    /// <typeparam name="TOut">The output value type.</typeparam>
    /// <param name="result">The result to map.</param>
    /// <param name="map">The mapping function.</param>
    /// <returns>A result with the mapped value if successful; otherwise, the original error.</returns>
    /// <exception cref="ArgumentNullException">Thrown when result or map is null.</exception>
    public static Result<TOut> Map<TIn, TOut>(this Result<TIn> result, Func<TIn, TOut> map)
    {
        if (result is null) throw new ArgumentNullException(nameof(result));
        if (map is null) throw new ArgumentNullException(nameof(map));

        return result.IsSuccess
            ? Result<TOut>.Success(map(result.Value))
            : Result<TOut>.Failure(result.Error);
    }

    /// <summary>
    /// Asynchronously maps the value of a successful result using the specified function.
    /// </summary>
    /// <typeparam name="TIn">The input value type.</typeparam>
    /// <typeparam name="TOut">The output value type.</typeparam>
    /// <param name="result">The result to map.</param>
    /// <param name="map">The asynchronous mapping function.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task that represents the asynchronous operation and contains the mapped result.</returns>
    /// <exception cref="ArgumentNullException">Thrown when result or map is null.</exception>
    public static async Task<Result<TOut>> MapAsync<TIn, TOut>(
        this Result<TIn> result,
        Func<TIn, Task<TOut>> map,
        CancellationToken cancellationToken = default)
    {
        if (result is null) throw new ArgumentNullException(nameof(result));
        if (map is null) throw new ArgumentNullException(nameof(map));

        if (result.IsFailure)
        {
            return Result<TOut>.Failure(result.Error);
        }

        var mappedValue = await map(result.Value).ConfigureAwait(false);
        return Result<TOut>.Success(mappedValue);
    }

    /// <summary>
    /// Asynchronously maps the value of a successful result task using the specified function.
    /// </summary>
    /// <typeparam name="TIn">The input value type.</typeparam>
    /// <typeparam name="TOut">The output value type.</typeparam>
    /// <param name="resultTask">The result task to map.</param>
    /// <param name="map">The asynchronous mapping function.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task that represents the asynchronous operation and contains the mapped result.</returns>
    /// <exception cref="ArgumentNullException">Thrown when resultTask or map is null.</exception>
    public static async Task<Result<TOut>> MapAsync<TIn, TOut>(
        this Task<Result<TIn>> resultTask,
        Func<TIn, Task<TOut>> map,
        CancellationToken cancellationToken = default)
    {
        if (resultTask is null) throw new ArgumentNullException(nameof(resultTask));
        if (map is null) throw new ArgumentNullException(nameof(map));

        var result = await resultTask.ConfigureAwait(false);
        return await result.MapAsync(map, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>
    /// Binds the value of a successful result to another operation that returns a result.
    /// </summary>
    /// <typeparam name="TIn">The input value type.</typeparam>
    /// <typeparam name="TOut">The output value type.</typeparam>
    /// <param name="result">The result to bind.</param>
    /// <param name="bind">The binding function.</param>
    /// <returns>The result of the binding function if successful; otherwise, the original error.</returns>
    /// <exception cref="ArgumentNullException">Thrown when result or bind is null.</exception>
    public static Result<TOut> Bind<TIn, TOut>(this Result<TIn> result, Func<TIn, Result<TOut>> bind)
    {
        if (result is null) throw new ArgumentNullException(nameof(result));
        if (bind is null) throw new ArgumentNullException(nameof(bind));

        return result.IsSuccess
            ? bind(result.Value)
            : Result<TOut>.Failure(result.Error);
    }

    /// <summary>
    /// Binds a successful non-generic result to another operation that returns a result.
    /// </summary>
    /// <typeparam name="TOut">The output value type.</typeparam>
    /// <param name="result">The result to bind.</param>
    /// <param name="bind">The binding function.</param>
    /// <returns>The result of the binding function if successful; otherwise, the original error.</returns>
    /// <exception cref="ArgumentNullException">Thrown when result or bind is null.</exception>
    public static Result<TOut> Bind<TOut>(this Result result, Func<Result<TOut>> bind)
    {
        if (result is null) throw new ArgumentNullException(nameof(result));
        if (bind is null) throw new ArgumentNullException(nameof(bind));

        return result.IsSuccess
            ? bind()
            : Result<TOut>.Failure(result.Error);
    }

    /// <summary>
    /// Asynchronously binds the value of a successful result to another operation that returns a result.
    /// </summary>
    /// <typeparam name="TIn">The input value type.</typeparam>
    /// <typeparam name="TOut">The output value type.</typeparam>
    /// <param name="result">The result to bind.</param>
    /// <param name="bind">The asynchronous binding function.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task that represents the asynchronous operation and contains the bound result.</returns>
    /// <exception cref="ArgumentNullException">Thrown when result or bind is null.</exception>
    public static async Task<Result<TOut>> BindAsync<TIn, TOut>(
        this Result<TIn> result,
        Func<TIn, Task<Result<TOut>>> bind,
        CancellationToken cancellationToken = default)
    {
        if (result is null) throw new ArgumentNullException(nameof(result));
        if (bind is null) throw new ArgumentNullException(nameof(bind));

        if (result.IsFailure)
        {
            return Result<TOut>.Failure(result.Error);
        }

        return await bind(result.Value).ConfigureAwait(false);
    }

    /// <summary>
    /// Asynchronously binds the value of a successful result task to another operation that returns a result.
    /// </summary>
    /// <typeparam name="TIn">The input value type.</typeparam>
    /// <typeparam name="TOut">The output value type.</typeparam>
    /// <param name="resultTask">The result task to bind.</param>
    /// <param name="bind">The asynchronous binding function.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task that represents the asynchronous operation and contains the bound result.</returns>
    /// <exception cref="ArgumentNullException">Thrown when resultTask or bind is null.</exception>
    public static async Task<Result<TOut>> BindAsync<TIn, TOut>(
        this Task<Result<TIn>> resultTask,
        Func<TIn, Task<Result<TOut>>> bind,
        CancellationToken cancellationToken = default)
    {
        if (resultTask is null) throw new ArgumentNullException(nameof(resultTask));
        if (bind is null) throw new ArgumentNullException(nameof(bind));

        var result = await resultTask.ConfigureAwait(false);
        return await result.BindAsync(bind, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>
    /// Matches the result and executes the appropriate function.
    /// </summary>
    /// <typeparam name="T">The value type.</typeparam>
    /// <typeparam name="TOut">The output type.</typeparam>
    /// <param name="result">The result to match.</param>
    /// <param name="onSuccess">The function to execute on success.</param>
    /// <param name="onFailure">The function to execute on failure.</param>
    /// <returns>The result of the executed function.</returns>
    /// <exception cref="ArgumentNullException">Thrown when any parameter is null.</exception>
    public static TOut Match<T, TOut>(
        this Result<T> result,
        Func<T, TOut> onSuccess,
        Func<Error, TOut> onFailure)
    {
        if (result is null) throw new ArgumentNullException(nameof(result));
        if (onSuccess is null) throw new ArgumentNullException(nameof(onSuccess));
        if (onFailure is null) throw new ArgumentNullException(nameof(onFailure));

        return result.IsSuccess
            ? onSuccess(result.Value)
            : onFailure(result.Error);
    }

    /// <summary>
    /// Matches a non-generic result and executes the appropriate function.
    /// </summary>
    /// <typeparam name="TOut">The output type.</typeparam>
    /// <param name="result">The result to match.</param>
    /// <param name="onSuccess">The function to execute on success.</param>
    /// <param name="onFailure">The function to execute on failure.</param>
    /// <returns>The result of the executed function.</returns>
    /// <exception cref="ArgumentNullException">Thrown when any parameter is null.</exception>
    public static TOut Match<TOut>(
        this Result result,
        Func<TOut> onSuccess,
        Func<Error, TOut> onFailure)
    {
        if (result is null) throw new ArgumentNullException(nameof(result));
        if (onSuccess is null) throw new ArgumentNullException(nameof(onSuccess));
        if (onFailure is null) throw new ArgumentNullException(nameof(onFailure));

        return result.IsSuccess
            ? onSuccess()
            : onFailure(result.Error);
    }

    /// <summary>
    /// Asynchronously matches the result and executes the appropriate function.
    /// </summary>
    /// <typeparam name="T">The value type.</typeparam>
    /// <typeparam name="TOut">The output type.</typeparam>
    /// <param name="result">The result to match.</param>
    /// <param name="onSuccess">The asynchronous function to execute on success.</param>
    /// <param name="onFailure">The asynchronous function to execute on failure.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task that represents the asynchronous operation and contains the match result.</returns>
    /// <exception cref="ArgumentNullException">Thrown when any parameter is null.</exception>
    public static async Task<TOut> MatchAsync<T, TOut>(
        this Result<T> result,
        Func<T, Task<TOut>> onSuccess,
        Func<Error, Task<TOut>> onFailure,
        CancellationToken cancellationToken = default)
    {
        if (result is null) throw new ArgumentNullException(nameof(result));
        if (onSuccess is null) throw new ArgumentNullException(nameof(onSuccess));
        if (onFailure is null) throw new ArgumentNullException(nameof(onFailure));

        return result.IsSuccess
            ? await onSuccess(result.Value).ConfigureAwait(false)
            : await onFailure(result.Error).ConfigureAwait(false);
    }
}
