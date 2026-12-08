using System.Text.Json;
using System.Text.Json.Serialization;

namespace ResultContracts.Json;

/// <summary>
/// Extension methods for configuring JSON serialization of ResultContracts types.
/// </summary>
public static class JsonSerializerOptionsExtensions
{
    /// <summary>
    /// Adds ResultContracts JSON converters to the specified JsonSerializerOptions.
    /// </summary>
    /// <param name="options">The JsonSerializerOptions to configure.</param>
    /// <returns>The configured JsonSerializerOptions for chaining.</returns>
    /// <exception cref="ArgumentNullException">Thrown when options is null.</exception>
    public static JsonSerializerOptions AddResultContractsConverters(this JsonSerializerOptions options)
    {
        if (options is null)
        {
            throw new ArgumentNullException(nameof(options));
        }

        options.Converters.Add(new ErrorCategoryConverter());
        options.Converters.Add(new ValidationErrorConverter());
        options.Converters.Add(new ErrorConverter());
        options.Converters.Add(new ResultConverter());
        options.Converters.Add(new ResultConverterFactory());

        return options;
    }
}
