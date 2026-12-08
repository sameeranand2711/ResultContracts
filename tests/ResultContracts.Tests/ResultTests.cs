namespace ResultContracts.Tests;

public class ResultTests
{
    [Fact]
    public void Success_CreatesSuccessfulResult()
    {
        var result = Result.Success();

        Assert.True(result.IsSuccess);
        Assert.False(result.IsFailure);
    }

    [Fact]
    public void Failure_CreatesFailedResult()
    {
        var error = Error.Create("test.error", ErrorCategories.Validation, "Test error");
        var result = Result.Failure(error);

        Assert.False(result.IsSuccess);
        Assert.True(result.IsFailure);
        Assert.Equal(error, result.Error);
    }

    [Fact]
    public void Failure_WithNullError_ThrowsArgumentNullException()
    {
        Assert.Throws<ArgumentNullException>(() => Result.Failure(null!));
    }

    [Fact]
    public void Error_OnSuccessfulResult_ThrowsInvalidOperationException()
    {
        var result = Result.Success();

        Assert.Throws<InvalidOperationException>(() => result.Error);
    }

    [Fact]
    public void TryGetError_OnSuccessfulResult_ReturnsFalse()
    {
        var result = Result.Success();

        var hasError = result.TryGetError(out var error);

        Assert.False(hasError);
        Assert.Null(error);
    }

    [Fact]
    public void TryGetError_OnFailedResult_ReturnsTrue()
    {
        var expectedError = Error.Create("test.error", ErrorCategories.Validation, "Test error");
        var result = Result.Failure(expectedError);

        var hasError = result.TryGetError(out var error);

        Assert.True(hasError);
        Assert.Equal(expectedError, error);
    }
}

public class ResultOfTTests
{
    [Fact]
    public void Success_WithValue_CreatesSuccessfulResult()
    {
        var result = Result<int>.Success(42);

        Assert.True(result.IsSuccess);
        Assert.False(result.IsFailure);
        Assert.Equal(42, result.Value);
    }

    [Fact]
    public void Success_WithNullValue_ThrowsArgumentNullException()
    {
        Assert.Throws<ArgumentNullException>(() => Result<string>.Success(null!));
    }

    [Fact]
    public void Success_WithDefaultValueType_Succeeds()
    {
        var result = Result<int>.Success(0);

        Assert.True(result.IsSuccess);
        Assert.Equal(0, result.Value);
    }

    [Fact]
    public void Failure_CreatesFailedResult()
    {
        var error = Error.Create("test.error", ErrorCategories.Validation, "Test error");
        var result = Result<int>.Failure(error);

        Assert.False(result.IsSuccess);
        Assert.True(result.IsFailure);
        Assert.Equal(error, result.Error);
    }

    [Fact]
    public void Value_OnFailedResult_ThrowsInvalidOperationException()
    {
        var error = Error.Create("test.error", ErrorCategories.Validation, "Test error");
        var result = Result<int>.Failure(error);

        Assert.Throws<InvalidOperationException>(() => result.Value);
    }

    [Fact]
    public void Error_OnSuccessfulResult_ThrowsInvalidOperationException()
    {
        var result = Result<int>.Success(42);

        Assert.Throws<InvalidOperationException>(() => result.Error);
    }

    [Fact]
    public void TryGetValue_OnSuccessfulResult_ReturnsTrue()
    {
        var result = Result<int>.Success(42);

        var hasValue = result.TryGetValue(out var value);

        Assert.True(hasValue);
        Assert.Equal(42, value);
    }

    [Fact]
    public void TryGetValue_OnFailedResult_ReturnsFalse()
    {
        var error = Error.Create("test.error", ErrorCategories.Validation, "Test error");
        var result = Result<int>.Failure(error);

        var hasValue = result.TryGetValue(out var value);

        Assert.False(hasValue);
        Assert.Equal(default, value);
    }
}
