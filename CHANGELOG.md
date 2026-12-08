# Changelog

All notable changes to this project will be documented in this file.

## [1.0.0-rc.1] - 2024-12-08

### Added

#### Core Library (ResultContracts)
- `Result` and `Result<T>` immutable types for operation outcomes
- `Error` immutable error representation with code, category, message, and optional details
- `ErrorCategory` immutable string-backed category type with value equality
- `ErrorCategories` static class with 14 predefined standard categories
- `ValidationError` immutable field-level validation error type
- Result composition extensions: `Map`, `Bind`, `Match` with sync and async variants
- `ResultCombinators` for combining results and aggregating validation errors
- Structured error details support for serialization-safe value types
- Null-safety through nullable reference type annotations
- Zero external package dependencies

#### JSON Library (ResultContracts.Json)
- System.Text.Json converters for all ResultContracts types
- `ErrorCategoryConverter` for custom categories
- `ValidationErrorConverter` for field-level errors
- `ErrorConverter` for complete error serialization
- `ResultConverter` for non-generic results
- `ResultConverterFactory` for generic results
- `JsonSerializerOptions.AddResultContractsConverters()` extension
- Stable camelCase property names for envelope contracts
- Support for custom error categories and structured details
- Round-trip serialization validation

#### ASP.NET Core Library (ResultContracts.AspNetCore)
- `ResultMappingOptions` for configuring HTTP status code mappings
- `ProblemDetailsFactory` for creating RFC 9110-compliant Problem Details
- `ResultMappingExtensions` for Minimal APIs and MVC controllers
- `ToHttpResult` and `ToActionResult` extension methods
- Support for 201 Created and 204 No Content responses
- Default HTTP status code mappings for all standard categories
- Error code and category mapping precedence (code > category > fallback)
- Validation Problem Details with field-level error preservation
- Safe HTTP 5xx message defaults (configurable)
- Optional structured detail exposure (disabled by default)
- Support for correlation IDs in Problem Details extensions

### Design Decisions

- Non-generic `Result` for operations without return values
- Generic `Result<T>` enforces value presence on success
- Null success values rejected; default value types (0, false) permitted
- Error immutability through defensive copying of collections
- First-failure semantics for general result combination
- Validation aggregation preserves all field-level errors
- Cancellation propagates normally (not converted to failures)
- Unexpected exceptions propagate normally
- Core library has zero dependencies
- Deterministic builds enabled
- XML documentation included in packages

### Known Limitations

- Native AOT and trimming compatibility not verified
- gRPC integration deferred to future release
- No automatic retry, logging, or telemetry
- Transport-specific headers (Retry-After, WWW-Authenticate) remain consumer responsibility
- Idempotency response replay not implemented
- HttpContext required for Minimal API Problem Details (instance path)

[1.0.0-rc.1]: https://github.com/sameer/ResultContracts/releases/tag/v1.0.0-rc.1
