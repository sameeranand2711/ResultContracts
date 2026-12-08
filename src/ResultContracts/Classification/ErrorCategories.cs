namespace ResultContracts;

/// <summary>
/// Provides standard predefined error categories.
/// </summary>
public static class ErrorCategories
{
    /// <summary>
    /// Validation error category.
    /// </summary>
    public static readonly ErrorCategory Validation = ErrorCategory.Create("validation");

    /// <summary>
    /// Resource not found category.
    /// </summary>
    public static readonly ErrorCategory NotFound = ErrorCategory.Create("not_found");

    /// <summary>
    /// Conflict category.
    /// </summary>
    public static readonly ErrorCategory Conflict = ErrorCategory.Create("conflict");

    /// <summary>
    /// Unauthorized access category.
    /// </summary>
    public static readonly ErrorCategory Unauthorized = ErrorCategory.Create("unauthorized");

    /// <summary>
    /// Forbidden access category.
    /// </summary>
    public static readonly ErrorCategory Forbidden = ErrorCategory.Create("forbidden");

    /// <summary>
    /// Duplicate request category.
    /// </summary>
    public static readonly ErrorCategory DuplicateRequest = ErrorCategory.Create("duplicate_request");

    /// <summary>
    /// Business rule violation category.
    /// </summary>
    public static readonly ErrorCategory BusinessRuleViolation = ErrorCategory.Create("business_rule_violation");

    /// <summary>
    /// Precondition failed category.
    /// </summary>
    public static readonly ErrorCategory PreconditionFailed = ErrorCategory.Create("precondition_failed");

    /// <summary>
    /// Rate limited category.
    /// </summary>
    public static readonly ErrorCategory RateLimited = ErrorCategory.Create("rate_limited");

    /// <summary>
    /// Dependency unavailable category.
    /// </summary>
    public static readonly ErrorCategory DependencyUnavailable = ErrorCategory.Create("dependency_unavailable");

    /// <summary>
    /// Timeout category.
    /// </summary>
    public static readonly ErrorCategory Timeout = ErrorCategory.Create("timeout");

    /// <summary>
    /// Temporary failure category.
    /// </summary>
    public static readonly ErrorCategory TemporaryFailure = ErrorCategory.Create("temporary_failure");

    /// <summary>
    /// Permanent failure category.
    /// </summary>
    public static readonly ErrorCategory PermanentFailure = ErrorCategory.Create("permanent_failure");

    /// <summary>
    /// Unclassified error category.
    /// </summary>
    public static readonly ErrorCategory Unclassified = ErrorCategory.Create("unclassified");
}
