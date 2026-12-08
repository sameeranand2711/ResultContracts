using System.Text.Json;
using System.Text.Json.Serialization;

namespace ResultContracts.Json;

/// <summary>
/// JSON converter for non-generic Result.
/// </summary>
public sealed class ResultConverter : JsonConverter<Result>
{
    /// <inheritdoc/>
    public override Result Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        if (reader.TokenType != JsonTokenType.StartObject)
        {
            throw new JsonException($"Expected StartObject token, got {reader.TokenType}.");
        }

        bool? isSuccess = null;
        Error? error = null;
        bool hasValue = false;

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
                case "isSuccess":
                    isSuccess = reader.GetBoolean();
                    break;
                case "error":
                    error = JsonSerializer.Deserialize<Error>(ref reader, options);
                    break;
                case "value":
                    hasValue = true;
                    reader.Skip();
                    break;
                default:
                    reader.Skip();
                    break;
            }
        }

        if (!isSuccess.HasValue)
        {
            throw new JsonException("Result isSuccess property is required.");
        }

        if (hasValue)
        {
            throw new JsonException("Non-generic Result cannot contain a value property.");
        }

        if (isSuccess.Value)
        {
            if (error is not null)
            {
                throw new JsonException("Successful result cannot contain an error.");
            }
            return Result.Success();
        }
        else
        {
            if (error is null)
            {
                throw new JsonException("Failed result must contain an error.");
            }
            return Result.Failure(error);
        }
    }

    /// <inheritdoc/>
    public override void Write(Utf8JsonWriter writer, Result value, JsonSerializerOptions options)
    {
        writer.WriteStartObject();
        writer.WriteBoolean("isSuccess", value.IsSuccess);

        if (value.IsFailure)
        {
            writer.WritePropertyName("error");
            JsonSerializer.Serialize(writer, value.Error, options);
        }

        writer.WriteEndObject();
    }
}
