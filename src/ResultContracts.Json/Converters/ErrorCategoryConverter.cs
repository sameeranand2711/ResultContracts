using System.Text.Json;
using System.Text.Json.Serialization;

namespace ResultContracts.Json;

/// <summary>
/// JSON converter for ErrorCategory.
/// </summary>
public sealed class ErrorCategoryConverter : JsonConverter<ErrorCategory>
{
    /// <inheritdoc/>
    public override ErrorCategory Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        if (reader.TokenType == JsonTokenType.Null)
        {
            throw new JsonException("ErrorCategory cannot be null.");
        }

        if (reader.TokenType != JsonTokenType.String)
        {
            throw new JsonException($"Expected string token for ErrorCategory, got {reader.TokenType}.");
        }

        var value = reader.GetString();
        if (string.IsNullOrWhiteSpace(value))
        {
            throw new JsonException("ErrorCategory value cannot be null, empty, or whitespace.");
        }

        return ErrorCategory.Create(value);
    }

    /// <inheritdoc/>
    public override void Write(Utf8JsonWriter writer, ErrorCategory value, JsonSerializerOptions options)
    {
        if (value is null)
        {
            throw new JsonException("ErrorCategory cannot be null.");
        }

        writer.WriteStringValue(value.Value);
    }
}
