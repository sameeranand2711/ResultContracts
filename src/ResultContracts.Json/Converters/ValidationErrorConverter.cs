using System.Text.Json;
using System.Text.Json.Serialization;

namespace ResultContracts.Json;

/// <summary>
/// JSON converter for ValidationError.
/// </summary>
public sealed class ValidationErrorConverter : JsonConverter<ValidationError>
{
    /// <inheritdoc/>
    public override ValidationError Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        if (reader.TokenType != JsonTokenType.StartObject)
        {
            throw new JsonException($"Expected StartObject token, got {reader.TokenType}.");
        }

        string? field = null;
        string? code = null;
        string? message = null;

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
                case "field":
                    field = reader.GetString();
                    break;
                case "code":
                    code = reader.GetString();
                    break;
                case "message":
                    message = reader.GetString();
                    break;
                default:
                    reader.Skip();
                    break;
            }
        }

        if (string.IsNullOrWhiteSpace(field))
        {
            throw new JsonException("ValidationError field is required.");
        }

        if (string.IsNullOrWhiteSpace(code))
        {
            throw new JsonException("ValidationError code is required.");
        }

        if (string.IsNullOrWhiteSpace(message))
        {
            throw new JsonException("ValidationError message is required.");
        }

        return new ValidationError(field, code, message);
    }

    /// <inheritdoc/>
    public override void Write(Utf8JsonWriter writer, ValidationError value, JsonSerializerOptions options)
    {
        writer.WriteStartObject();
        writer.WriteString("field", value.Field);
        writer.WriteString("code", value.Code);
        writer.WriteString("message", value.Message);
        writer.WriteEndObject();
    }
}
