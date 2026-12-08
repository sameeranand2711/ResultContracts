using System.Text.Json;
using System.Text.Json.Serialization;

namespace ResultContracts.Json;

/// <summary>
/// JSON converter for Error.
/// </summary>
public sealed class ErrorConverter : JsonConverter<Error>
{
    /// <inheritdoc/>
    public override Error Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        if (reader.TokenType != JsonTokenType.StartObject)
        {
            throw new JsonException($"Expected StartObject token, got {reader.TokenType}.");
        }

        string? code = null;
        ErrorCategory? category = null;
        string? message = null;
        Dictionary<string, object?>? details = null;
        List<ValidationError>? validationErrors = null;
        string? correlationId = null;

        while (reader.Read())
        {
            if (reader.TokenType == JsonTokenType.EndObject)
            {
                break;
            }

            if (reader.TokenType != JsonTokenType.PropertyName)
            {
                throw new JsonException($"Expected PropertyName token, got {reader.TokenType}.");
            }

            var propertyName = reader.GetString();
            reader.Read();

            switch (propertyName)
            {
                case "code":
                    code = reader.GetString();
                    break;
                case "category":
                    category = JsonSerializer.Deserialize<ErrorCategory>(ref reader, options);
                    break;
                case "message":
                    message = reader.GetString();
                    break;
                case "details":
                    if (reader.TokenType != JsonTokenType.Null)
                    {
                        details = JsonSerializer.Deserialize<Dictionary<string, object?>>(ref reader, options);
                    }
                    break;
                case "validationErrors":
                    if (reader.TokenType != JsonTokenType.Null)
                    {
                        validationErrors = JsonSerializer.Deserialize<List<ValidationError>>(ref reader, options);
                    }
                    break;
                case "correlationId":
                    correlationId = reader.GetString();
                    break;
                default:
                    reader.Skip();
                    break;
            }
        }

        if (string.IsNullOrWhiteSpace(code))
        {
            throw new JsonException("Error code is required.");
        }

        if (category is null)
        {
            throw new JsonException("Error category is required.");
        }

        if (string.IsNullOrWhiteSpace(message))
        {
            throw new JsonException("Error message is required.");
        }

        return Error.Create(code, category, message, details, validationErrors, correlationId);
    }

    /// <inheritdoc/>
    public override void Write(Utf8JsonWriter writer, Error value, JsonSerializerOptions options)
    {
        writer.WriteStartObject();
        writer.WriteString("code", value.Code);
        writer.WritePropertyName("category");
        JsonSerializer.Serialize(writer, value.Category, options);
        writer.WriteString("message", value.Message);

        if (value.Details is not null)
        {
            writer.WritePropertyName("details");
            JsonSerializer.Serialize(writer, value.Details, options);
        }

        if (value.ValidationErrors is not null && value.ValidationErrors.Count > 0)
        {
            writer.WritePropertyName("validationErrors");
            JsonSerializer.Serialize(writer, value.ValidationErrors, options);
        }

        if (!string.IsNullOrWhiteSpace(value.CorrelationId))
        {
            writer.WriteString("correlationId", value.CorrelationId);
        }

        writer.WriteEndObject();
    }
}
