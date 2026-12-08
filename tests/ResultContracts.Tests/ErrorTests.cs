namespace ResultContracts.Tests;

public class ErrorTests
{
    [Fact]
    public void Create_WithValidParameters_CreatesError()
    {
        var error = Error.Create("test.error", ErrorCategories.Validation, "Test message");

        Assert.Equal("test.error", error.Code);
        Assert.Equal(ErrorCategories.Validation, error.Category);
        Assert.Equal("Test message", error.Message);
        Assert.Null(error.Details);
        Assert.Null(error.ValidationErrors);
        Assert.Null(error.CorrelationId);
    }

    [Theory]
    [InlineData(null!)]
    [InlineData("")]
    [InlineData("   ")]
    public void Create_WithInvalidCode_ThrowsArgumentException(string? code)
    {
        Assert.Throws<ArgumentException>(() =>
            Error.Create(code!, ErrorCategories.Validation, "Test message"));
    }

    [Fact]
    public void Create_WithNullCategory_ThrowsArgumentNullException()
    {
        Assert.Throws<ArgumentNullException>(() =>
            Error.Create("test.error", null!, "Test message"));
    }

    [Theory]
    [InlineData(null!)]
    [InlineData("")]
    [InlineData("   ")]
    public void Create_WithInvalidMessage_ThrowsArgumentException(string? message)
    {
        Assert.Throws<ArgumentException>(() =>
            Error.Create("test.error", ErrorCategories.Validation, message!));
    }

    [Fact]
    public void Create_WithDetails_PreservesDetails()
    {
        var details = new Dictionary<string, object?>
        {
            ["field1"] = "value1",
            ["field2"] = 42,
            ["field3"] = true
        };

        var error = Error.Create("test.error", ErrorCategories.Validation, "Test", details);

        Assert.NotNull(error.Details);
        Assert.Equal("value1", error.Details["field1"]);
        Assert.Equal(42, error.Details["field2"]);
        Assert.Equal(true, error.Details["field3"]);
    }

    [Fact]
    public void Create_WithValidationErrors_PreservesValidationErrors()
    {
        var validationErrors = new List<ValidationError>
        {
            new ValidationError("field1", "required", "Field is required"),
            new ValidationError("field2", "invalid", "Field is invalid")
        };

        var error = Error.Create("test.error", ErrorCategories.Validation, "Test", validationErrors: validationErrors);

        Assert.NotNull(error.ValidationErrors);
        Assert.Equal(2, error.ValidationErrors.Count);
        Assert.Equal("field1", error.ValidationErrors[0].Field);
        Assert.Equal("field2", error.ValidationErrors[1].Field);
    }

    [Fact]
    public void Create_WithCorrelationId_PreservesCorrelationId()
    {
        var error = Error.Create("test.error", ErrorCategories.Validation, "Test", correlationId: "corr-123");

        Assert.Equal("corr-123", error.CorrelationId);
    }

    [Fact]
    public void Create_WithUnsupportedDetailType_ThrowsArgumentException()
    {
        var details = new Dictionary<string, object?>
        {
            ["field1"] = new object()
        };

        Assert.Throws<ArgumentException>(() =>
            Error.Create("test.error", ErrorCategories.Validation, "Test", details));
    }

    [Fact]
    public void Details_AreImmutable()
    {
        var details = new Dictionary<string, object?> { ["field1"] = "value1" };
        var error = Error.Create("test.error", ErrorCategories.Validation, "Test", details);

        details["field1"] = "modified";

        Assert.Equal("value1", error.Details!["field1"]);
    }
}

public class ErrorCategoryTests
{
    [Fact]
    public void Create_WithValidValue_CreatesCategory()
    {
        var category = ErrorCategory.Create("custom_category");

        Assert.Equal("custom_category", category.Value);
    }

    [Theory]
    [InlineData(null!)]
    [InlineData("")]
    [InlineData("   ")]
    public void Create_WithInvalidValue_ThrowsArgumentException(string? value)
    {
        Assert.Throws<ArgumentException>(() => ErrorCategory.Create(value!));
    }

    [Fact]
    public void Equals_WithSameValue_ReturnsTrue()
    {
        var category1 = ErrorCategory.Create("test");
        var category2 = ErrorCategory.Create("test");

        Assert.Equal(category1, category2);
        Assert.True(category1 == category2);
        Assert.False(category1 != category2);
    }

    [Fact]
    public void Equals_WithDifferentValue_ReturnsFalse()
    {
        var category1 = ErrorCategory.Create("test1");
        var category2 = ErrorCategory.Create("test2");

        Assert.NotEqual(category1, category2);
        Assert.False(category1 == category2);
        Assert.True(category1 != category2);
    }

    [Fact]
    public void GetHashCode_WithSameValue_ReturnsSameHashCode()
    {
        var category1 = ErrorCategory.Create("test");
        var category2 = ErrorCategory.Create("test");

        Assert.Equal(category1.GetHashCode(), category2.GetHashCode());
    }

    [Fact]
    public void StandardCategories_HaveExpectedValues()
    {
        Assert.Equal("validation", ErrorCategories.Validation.Value);
        Assert.Equal("not_found", ErrorCategories.NotFound.Value);
        Assert.Equal("conflict", ErrorCategories.Conflict.Value);
        Assert.Equal("unauthorized", ErrorCategories.Unauthorized.Value);
        Assert.Equal("forbidden", ErrorCategories.Forbidden.Value);
    }
}

public class ValidationErrorTests
{
    [Fact]
    public void Constructor_WithValidParameters_CreatesValidationError()
    {
        var validationError = new ValidationError("email", "invalid", "Email is invalid");

        Assert.Equal("email", validationError.Field);
        Assert.Equal("invalid", validationError.Code);
        Assert.Equal("Email is invalid", validationError.Message);
    }

    [Theory]
    [InlineData(null!)]
    [InlineData("")]
    [InlineData("   ")]
    public void Constructor_WithInvalidField_ThrowsArgumentException(string? field)
    {
        Assert.Throws<ArgumentException>(() =>
            new ValidationError(field!, "code", "message"));
    }

    [Theory]
    [InlineData(null!)]
    [InlineData("")]
    [InlineData("   ")]
    public void Constructor_WithInvalidCode_ThrowsArgumentException(string? code)
    {
        Assert.Throws<ArgumentException>(() =>
            new ValidationError("field", code!, "message"));
    }

    [Theory]
    [InlineData(null!)]
    [InlineData("")]
    [InlineData("   ")]
    public void Constructor_WithInvalidMessage_ThrowsArgumentException(string? message)
    {
        Assert.Throws<ArgumentException>(() =>
            new ValidationError("field", "code", message!));
    }
}
