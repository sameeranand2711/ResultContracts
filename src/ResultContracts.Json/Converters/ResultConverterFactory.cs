using System.Text.Json;
using System.Text.Json.Serialization;

namespace ResultContracts.Json;

/// <summary>
/// JSON converter factory for Result&lt;T&gt;.
/// </summary>
public sealed class ResultConverterFactory : JsonConverterFactory
{
    /// <inheritdoc/>
    public override bool CanConvert(Type typeToConvert)
    {
        if (!typeToConvert.IsGenericType)
        {
            return false;
        }

        return typeToConvert.GetGenericTypeDefinition() == typeof(Result<>);
    }

    /// <inheritdoc/>
    public override JsonConverter CreateConverter(Type typeToConvert, JsonSerializerOptions options)
    {
        var valueType = typeToConvert.GetGenericArguments()[0];
        var converterType = typeof(ResultOfTConverter<>).MakeGenericType(valueType);
        return (JsonConverter)Activator.CreateInstance(converterType)!;
    }

    private sealed class ResultOfTConverter<T> : JsonConverter<Result<T>>
    {
        public override Result<T> Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
        {
            if (reader.TokenType != JsonTokenType.StartObject)
            {
                throw new JsonException($"Expected StartObject token, got {reader.TokenType}.");
            }

            bool? isSuccess = null;
            T? value = default;
            Error? error = null;
            bool hasValue = false;
            bool hasError = false;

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
                    case "value":
                        value = JsonSerializer.Deserialize<T>(ref reader, options);
                        hasValue = true;
                        break;
                    case "error":
                        error = JsonSerializer.Deserialize<Error>(ref reader, options);
                        hasError = true;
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

            if (isSuccess.Value)
            {
                if (hasError)
                {
                    throw new JsonException("Successful result cannot contain an error.");
                }
                if (!hasValue)
                {
                    throw new JsonException("Successful result must contain a value.");
                }
                if (value is null)
                {
                    throw new JsonException("Successful result value cannot be null.");
                }
                return Result<T>.Success(value);
            }
            else
            {
                if (hasValue)
                {
                    throw new JsonException("Failed result cannot contain a value.");
                }
                if (error is null)
                {
                    throw new JsonException("Failed result must contain an error.");
                }
                return Result<T>.Failure(error);
            }
        }

        public override void Write(Utf8JsonWriter writer, Result<T> value, JsonSerializerOptions options)
        {
            writer.WriteStartObject();
            writer.WriteBoolean("isSuccess", value.IsSuccess);

            if (value.IsSuccess)
            {
                writer.WritePropertyName("value");
                JsonSerializer.Serialize(writer, value.Value, options);
            }
            else
            {
                writer.WritePropertyName("error");
                JsonSerializer.Serialize(writer, value.Error, options);
            }

            writer.WriteEndObject();
        }
    }
}
