namespace ResultContracts.Tests;

public class CompositionTests
{
    [Fact]
    public void Map_OnSuccessfulResult_MapsValue()
    {
        var result = Result<int>.Success(42);

        var mapped = result.Map(x => x * 2);

        Assert.True(mapped.IsSuccess);
        Assert.Equal(84, mapped.Value);
    }

    [Fact]
    public void Map_OnFailedResult_PropagatesError()
    {
        var error = Error.Create("test.error", ErrorCategories.Validation, "Test");
        var result = Result<int>.Failure(error);

        var mapped = result.Map(x => x * 2);

        Assert.False(mapped.IsSuccess);
        Assert.Equal(error, mapped.Error);
    }

    [Fact]
    public void Bind_OnSuccessfulResult_ExecutesOperation()
    {
        var result = Result<int>.Success(42);

        var bound = result.Bind(x => Result<string>.Success(x.ToString()));

        Assert.True(bound.IsSuccess);
        Assert.Equal("42", bound.Value);
    }

    [Fact]
    public void Bind_OnFailedResult_DoesNotExecuteOperation()
    {
        var error = Error.Create("test.error", ErrorCategories.Validation, "Test");
        var result = Result<int>.Failure(error);
        var executed = false;

        var bound = result.Bind(x =>
        {
            executed = true;
            return Result<string>.Success(x.ToString());
        });

        Assert.False(executed);
        Assert.False(bound.IsSuccess);
        Assert.Equal(error, bound.Error);
    }

    [Fact]
    public void Bind_WhenOperationFails_ReturnsFailure()
    {
        var result = Result<int>.Success(42);
        var error = Error.Create("operation.failed", ErrorCategories.BusinessRuleViolation, "Operation failed");

        var bound = result.Bind(x => Result<string>.Failure(error));

        Assert.False(bound.IsSuccess);
        Assert.Equal(error, bound.Error);
    }

    [Fact]
    public void Match_OnSuccessfulResult_ExecutesOnSuccess()
    {
        var result = Result<int>.Success(42);

        var output = result.Match(
            onSuccess: x => $"Success: {x}",
            onFailure: e => $"Failure: {e.Message}");

        Assert.Equal("Success: 42", output);
    }

    [Fact]
    public void Match_OnFailedResult_ExecutesOnFailure()
    {
        var error = Error.Create("test.error", ErrorCategories.Validation, "Test error");
        var result = Result<int>.Failure(error);

        var output = result.Match(
            onSuccess: x => $"Success: {x}",
            onFailure: e => $"Failure: {e.Message}");

        Assert.Equal("Failure: Test error", output);
    }

    [Fact]
    public async Task MapAsync_OnSuccessfulResult_MapsValue()
    {
        var result = Result<int>.Success(42);

        var mapped = await result.MapAsync(async x =>
        {
            await Task.Delay(1);
            return x * 2;
        });

        Assert.True(mapped.IsSuccess);
        Assert.Equal(84, mapped.Value);
    }

    [Fact]
    public async Task MapAsync_OnFailedResult_DoesNotExecuteMap()
    {
        var error = Error.Create("test.error", ErrorCategories.Validation, "Test");
        var result = Result<int>.Failure(error);
        var executed = false;

        var mapped = await result.MapAsync(async x =>
        {
            executed = true;
            await Task.Delay(1);
            return x * 2;
        });

        Assert.False(executed);
        Assert.False(mapped.IsSuccess);
        Assert.Equal(error, mapped.Error);
    }

    [Fact]
    public async Task BindAsync_OnSuccessfulResult_ExecutesOperation()
    {
        var result = Result<int>.Success(42);

        var bound = await result.BindAsync(async x =>
        {
            await Task.Delay(1);
            return Result<string>.Success(x.ToString());
        });

        Assert.True(bound.IsSuccess);
        Assert.Equal("42", bound.Value);
    }

    [Fact]
    public async Task MatchAsync_OnSuccessfulResult_ExecutesOnSuccess()
    {
        var result = Result<int>.Success(42);

        var output = await result.MatchAsync(
            onSuccess: async x => { await Task.Delay(1); return $"Success: {x}"; },
            onFailure: async e => { await Task.Delay(1); return $"Failure: {e.Message}"; });

        Assert.Equal("Success: 42", output);
    }
}

public class CombinationTests
{
    [Fact]
    public void Combine_WithAllSuccessful_ReturnsSuccess()
    {
        var result1 = Result.Success();
        var result2 = Result.Success();
        var result3 = Result.Success();

        var combined = ResultCombinators.Combine(result1, result2, result3);

        Assert.True(combined.IsSuccess);
    }

    [Fact]
    public void Combine_WithOneFailure_ReturnsFirstFailure()
    {
        var result1 = Result.Success();
        var error2 = Error.Create("error.2", ErrorCategories.Validation, "Error 2");
        var result2 = Result.Failure(error2);
        var error3 = Error.Create("error.3", ErrorCategories.Validation, "Error 3");
        var result3 = Result.Failure(error3);

        var combined = ResultCombinators.Combine(result1, result2, result3);

        Assert.False(combined.IsSuccess);
        Assert.Equal(error2, combined.Error);
    }

    [Fact]
    public void Combine_WithEmptyArray_ReturnsSuccess()
    {
        var combined = ResultCombinators.Combine(Array.Empty<Result>());

        Assert.True(combined.IsSuccess);
    }

    [Fact]
    public void Combine_Generic_WithAllSuccessful_ReturnsAllValues()
    {
        var result1 = Result<int>.Success(1);
        var result2 = Result<int>.Success(2);
        var result3 = Result<int>.Success(3);

        var combined = ResultCombinators.Combine(result1, result2, result3);

        Assert.True(combined.IsSuccess);
        Assert.Equal(3, combined.Value.Count);
        Assert.Equal(1, combined.Value[0]);
        Assert.Equal(2, combined.Value[1]);
        Assert.Equal(3, combined.Value[2]);
    }

    [Fact]
    public void CombineValidation_WithAllSuccessful_ReturnsSuccess()
    {
        var result1 = Result.Success();
        var result2 = Result.Success();

        var combined = ResultCombinators.CombineValidation(
            new[] { result1, result2 },
            "validation.failed",
            "Validation failed");

        Assert.True(combined.IsSuccess);
    }

    [Fact]
    public void CombineValidation_WithValidationErrors_AggregatesErrors()
    {
        var validationErrors1 = new List<ValidationError>
        {
            new ValidationError("email", "required", "Email is required")
        };
        var error1 = Error.Create("validation.1", ErrorCategories.Validation, "Validation 1", validationErrors: validationErrors1);
        var result1 = Result.Failure(error1);

        var validationErrors2 = new List<ValidationError>
        {
            new ValidationError("password", "too_short", "Password too short")
        };
        var error2 = Error.Create("validation.2", ErrorCategories.Validation, "Validation 2", validationErrors: validationErrors2);
        var result2 = Result.Failure(error2);

        var combined = ResultCombinators.CombineValidation(
            new[] { result1, result2 },
            "validation.failed",
            "Validation failed");

        Assert.False(combined.IsSuccess);
        Assert.Equal("validation.failed", combined.Error.Code);
        Assert.Equal(ErrorCategories.Validation, combined.Error.Category);
        Assert.NotNull(combined.Error.ValidationErrors);
        Assert.Equal(2, combined.Error.ValidationErrors.Count);
        Assert.Equal("email", combined.Error.ValidationErrors[0].Field);
        Assert.Equal("password", combined.Error.ValidationErrors[1].Field);
    }

    [Fact]
    public void CombineValidation_WithNonValidationError_ReturnsFirstNonValidationError()
    {
        var validationError = Error.Create("validation.1", ErrorCategories.Validation, "Validation error");
        var result1 = Result.Failure(validationError);

        var nonValidationError = Error.Create("business.error", ErrorCategories.BusinessRuleViolation, "Business error");
        var result2 = Result.Failure(nonValidationError);

        var combined = ResultCombinators.CombineValidation(
            new[] { result1, result2 },
            "validation.failed",
            "Validation failed");

        Assert.False(combined.IsSuccess);
        Assert.Equal(nonValidationError, combined.Error);
    }

    [Fact]
    public void CombineValidation_WithValidationErrorWithoutFieldErrors_AddsGeneralError()
    {
        var error = Error.Create("validation.1", ErrorCategories.Validation, "General validation error");
        var result = Result.Failure(error);

        var combined = ResultCombinators.CombineValidation(
            new[] { result },
            "validation.failed",
            "Validation failed");

        Assert.False(combined.IsSuccess);
        Assert.NotNull(combined.Error.ValidationErrors);
        Assert.Single(combined.Error.ValidationErrors);
        Assert.Equal("_general", combined.Error.ValidationErrors[0].Field);
        Assert.Equal("validation.1", combined.Error.ValidationErrors[0].Code);
        Assert.Equal("General validation error", combined.Error.ValidationErrors[0].Message);
    }
}
