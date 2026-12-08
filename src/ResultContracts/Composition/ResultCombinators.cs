namespace ResultContracts;

/// <summary>
/// Provides methods for combining multiple results.
/// </summary>
public static class ResultCombinators
{
    /// <summary>
    /// Combines multiple results using first-failure semantics.
    /// </summary>
    /// <param name="results">The results to combine.</param>
    /// <returns>Success if all results succeeded; otherwise, the first failure.</returns>
    /// <exception cref="ArgumentNullException">Thrown when results is null or contains null entries.</exception>
    public static Result Combine(params Result[] results)
    {
        if (results is null)
        {
            throw new ArgumentNullException(nameof(results));
        }

        if (results.Length == 0)
        {
            return Result.Success();
        }

        for (int i = 0; i < results.Length; i++)
        {
            if (results[i] is null)
            {
                throw new ArgumentNullException(nameof(results), $"Result at index {i} is null.");
            }

            if (results[i].IsFailure)
            {
                return Result.Failure(results[i].Error);
            }
        }

        return Result.Success();
    }

    /// <summary>
    /// Combines multiple results using first-failure semantics.
    /// </summary>
    /// <param name="results">The results to combine.</param>
    /// <returns>Success if all results succeeded; otherwise, the first failure.</returns>
    /// <exception cref="ArgumentNullException">Thrown when results is null or contains null entries.</exception>
    public static Result Combine(IEnumerable<Result> results)
    {
        if (results is null)
        {
            throw new ArgumentNullException(nameof(results));
        }

        var resultsList = results.ToList();

        if (resultsList.Count == 0)
        {
            return Result.Success();
        }

        for (int i = 0; i < resultsList.Count; i++)
        {
            if (resultsList[i] is null)
            {
                throw new ArgumentNullException(nameof(results), $"Result at index {i} is null.");
            }

            if (resultsList[i].IsFailure)
            {
                return Result.Failure(resultsList[i].Error);
            }
        }

        return Result.Success();
    }

    /// <summary>
    /// Combines multiple generic results using first-failure semantics.
    /// </summary>
    /// <typeparam name="T">The value type.</typeparam>
    /// <param name="results">The results to combine.</param>
    /// <returns>Success with all values if all results succeeded; otherwise, the first failure.</returns>
    /// <exception cref="ArgumentNullException">Thrown when results is null or contains null entries.</exception>
    public static Result<IReadOnlyList<T>> Combine<T>(params Result<T>[] results)
    {
        if (results is null)
        {
            throw new ArgumentNullException(nameof(results));
        }

        if (results.Length == 0)
        {
            return Result<IReadOnlyList<T>>.Success(Array.Empty<T>());
        }

        var values = new List<T>(results.Length);

        for (int i = 0; i < results.Length; i++)
        {
            if (results[i] is null)
            {
                throw new ArgumentNullException(nameof(results), $"Result at index {i} is null.");
            }

            if (results[i].IsFailure)
            {
                return Result<IReadOnlyList<T>>.Failure(results[i].Error);
            }

            values.Add(results[i].Value);
        }

        return Result<IReadOnlyList<T>>.Success(values);
    }

    /// <summary>
    /// Combines multiple generic results using first-failure semantics.
    /// </summary>
    /// <typeparam name="T">The value type.</typeparam>
    /// <param name="results">The results to combine.</param>
    /// <returns>Success with all values if all results succeeded; otherwise, the first failure.</returns>
    /// <exception cref="ArgumentNullException">Thrown when results is null or contains null entries.</exception>
    public static Result<IReadOnlyList<T>> Combine<T>(IEnumerable<Result<T>> results)
    {
        if (results is null)
        {
            throw new ArgumentNullException(nameof(results));
        }

        var resultsList = results.ToList();

        if (resultsList.Count == 0)
        {
            return Result<IReadOnlyList<T>>.Success(Array.Empty<T>());
        }

        var values = new List<T>(resultsList.Count);

        for (int i = 0; i < resultsList.Count; i++)
        {
            if (resultsList[i] is null)
            {
                throw new ArgumentNullException(nameof(results), $"Result at index {i} is null.");
            }

            if (resultsList[i].IsFailure)
            {
                return Result<IReadOnlyList<T>>.Failure(resultsList[i].Error);
            }

            values.Add(resultsList[i].Value);
        }

        return Result<IReadOnlyList<T>>.Success(values);
    }

    /// <summary>
    /// Combines validation results, aggregating all field-level validation errors.
    /// </summary>
    /// <param name="validationResults">The validation results to combine.</param>
    /// <param name="aggregatedCode">The error code for the aggregated validation error.</param>
    /// <param name="aggregatedMessage">The message for the aggregated validation error.</param>
    /// <returns>Success if all validation results succeeded; otherwise, an aggregated validation error or the first non-validation failure.</returns>
    /// <exception cref="ArgumentNullException">Thrown when any required parameter is null or contains null entries.</exception>
    /// <exception cref="ArgumentException">Thrown when aggregatedCode or aggregatedMessage is null, empty, or whitespace.</exception>
    public static Result CombineValidation(
        IEnumerable<Result> validationResults,
        string aggregatedCode,
        string aggregatedMessage)
    {
        if (validationResults is null)
        {
            throw new ArgumentNullException(nameof(validationResults));
        }

        if (string.IsNullOrWhiteSpace(aggregatedCode))
        {
            throw new ArgumentException("Aggregated code cannot be null, empty, or whitespace.", nameof(aggregatedCode));
        }

        if (string.IsNullOrWhiteSpace(aggregatedMessage))
        {
            throw new ArgumentException("Aggregated message cannot be null, empty, or whitespace.", nameof(aggregatedMessage));
        }

        var resultsList = validationResults.ToList();

        if (resultsList.Count == 0)
        {
            return Result.Success();
        }

        var allValidationErrors = new List<ValidationError>();
        var hasAnyFailures = false;

        for (int i = 0; i < resultsList.Count; i++)
        {
            if (resultsList[i] is null)
            {
                throw new ArgumentNullException(nameof(validationResults), $"Result at index {i} is null.");
            }

            if (resultsList[i].IsFailure)
            {
                hasAnyFailures = true;
                var error = resultsList[i].Error;

                if (error.Category != ErrorCategories.Validation)
                {
                    return Result.Failure(error);
                }

                if (error.ValidationErrors is not null && error.ValidationErrors.Count > 0)
                {
                    allValidationErrors.AddRange(error.ValidationErrors);
                }
                else
                {
                    // Handle validation errors without field-level errors
                    allValidationErrors.Add(new ValidationError("_general", error.Code, error.Message));
                }
            }
        }

        if (!hasAnyFailures)
        {
            return Result.Success();
        }

        var aggregatedError = Error.Create(
            aggregatedCode,
            ErrorCategories.Validation,
            aggregatedMessage,
            validationErrors: allValidationErrors);

        return Result.Failure(aggregatedError);
    }
}
