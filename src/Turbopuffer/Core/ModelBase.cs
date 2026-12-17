using System.Text.Encodings.Web;
using System.Text.Json;
using Turbopuffer.Exceptions;
using Turbopuffer.Models.Namespaces;

namespace Turbopuffer.Core;

/// <summary>
/// The base class for all API objects with properties.
///
/// <para>API objects such as enums do not inherit from this class.</para>
/// </summary>
public abstract record class ModelBase
{
    protected ModelBase(ModelBase modelBase)
    {
        // Nothing to copy. Just so that subclasses can define copy constructors.
    }

    internal static readonly JsonSerializerOptions SerializerOptions = new()
    {
        Converters =
        {
            new FrozenDictionaryConverterFactory(),
            new ApiEnumConverter<string, DistanceMetric>(),
            new ApiEnumConverter<string, HighlightFragmentBy>(),
            new ApiEnumConverter<string, HighlightOffsetUnits>(),
            new ApiEnumConverter<string, Language>(),
            new ApiEnumConverter<string, OperationSummaryStatus>(),
            new ApiEnumConverter<string, SparseDistanceMetric>(),
            new ApiEnumConverter<string, Tokenizer>(),
            new ApiEnumConverter<string, VectorEncoding>(),
        },
        // Bodies are sent as application/json over HTTP, never embedded in HTML, so
        // HTML-sensitive characters (and `+`, which the default encoder escapes as
        // `\u002B`) don't need escaping. Relaxed escaping still produces valid JSON.
        Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping,
    };

    internal static readonly JsonSerializerOptions ToStringSerializerOptions = new(
        SerializerOptions
    )
    {
        WriteIndented = true,
    };

    /// <summary>
    /// Validates that all required fields are set and that each field's value is of the expected type.
    ///
    /// <para>This is useful for instances constructed from raw JSON data (e.g. deserialized from an API response).</para>
    ///
    /// <exception cref="TurbopufferInvalidDataException">
    /// Thrown when the instance does not pass validation.
    /// </exception>
    /// </summary>
    public abstract void Validate();
}
