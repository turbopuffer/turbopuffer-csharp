using System;
using System.Collections.Frozen;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Turbopuffer.Core;
using Turbopuffer.Exceptions;

namespace Turbopuffer.Models.Namespaces;

/// <summary>
/// The result of a finished asynchronous operation.
/// </summary>
[JsonConverter(typeof(OperationResultConverter))]
public record class OperationResult : ModelBase
{
    public object? Value { get; } = null;

    JsonElement? _element = null;

    public JsonElement Json
    {
        get
        {
            return this._element ??= JsonSerializer.SerializeToElement(
                this.Value,
                ModelBase.SerializerOptions
            );
        }
    }

    public OperationResult(OperationResultSuccess value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public OperationResult(OperationResultError value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public OperationResult(JsonElement element)
    {
        this._element = element;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="OperationResultSuccess"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickSuccess(out var value)) {
    ///     // `value` is of type `OperationResultSuccess`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickSuccess([NotNullWhen(true)] out OperationResultSuccess? value)
    {
        value = this.Value as OperationResultSuccess;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="OperationResultError"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickError(out var value)) {
    ///     // `value` is of type `OperationResultError`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickError([NotNullWhen(true)] out OperationResultError? value)
    {
        value = this.Value as OperationResultError;
        return value != null;
    }

    /// <summary>
    /// Calls the function parameter corresponding to the variant the instance was constructed with.
    ///
    /// <para>Use the <c>TryPick</c> method(s) if you don't need to handle every variant, or <see cref="Match"/>
    /// if you need your function parameters to return something.</para>
    ///
    /// <exception cref="TurbopufferInvalidDataException">
    /// Thrown when the instance was constructed with an unknown variant (e.g. deserialized from raw data
    /// that doesn't match any variant's expected shape).
    /// </exception>
    ///
    /// <example>
    /// <code>
    /// instance.Switch(
    ///     (OperationResultSuccess value) =&gt; {...},
    ///     (OperationResultError value) =&gt; {...}
    /// );
    /// </code>
    /// </example>
    /// </summary>
    public void Switch(Action<OperationResultSuccess> success, Action<OperationResultError> error)
    {
        switch (this.Value)
        {
            case OperationResultSuccess value:
                success(value);
                break;
            case OperationResultError value:
                error(value);
                break;
            default:
                throw new TurbopufferInvalidDataException(
                    "Data did not match any variant of OperationResult"
                );
        }
    }

    /// <summary>
    /// Calls the function parameter corresponding to the variant the instance was constructed with and
    /// returns its result.
    ///
    /// <para>Use the <c>TryPick</c> method(s) if you don't need to handle every variant, or <see cref="Switch"/>
    /// if you don't need your function parameters to return a value.</para>
    ///
    /// <exception cref="TurbopufferInvalidDataException">
    /// Thrown when the instance was constructed with an unknown variant (e.g. deserialized from raw data
    /// that doesn't match any variant's expected shape).
    /// </exception>
    ///
    /// <example>
    /// <code>
    /// var result = instance.Match(
    ///     (OperationResultSuccess value) =&gt; {...},
    ///     (OperationResultError value) =&gt; {...}
    /// );
    /// </code>
    /// </example>
    /// </summary>
    public T Match<T>(Func<OperationResultSuccess, T> success, Func<OperationResultError, T> error)
    {
        return this.Value switch
        {
            OperationResultSuccess value => success(value),
            OperationResultError value => error(value),
            _ => throw new TurbopufferInvalidDataException(
                "Data did not match any variant of OperationResult"
            ),
        };
    }

    public static implicit operator OperationResult(OperationResultSuccess value) => new(value);

    public static implicit operator OperationResult(OperationResultError value) => new(value);

    /// <summary>
    /// Validates that the instance was constructed with a known variant and that this variant is valid
    /// (based on its own <c>Validate</c> method).
    ///
    /// <para>This is useful for instances constructed from raw JSON data (e.g. deserialized from an API response).</para>
    ///
    /// <exception cref="TurbopufferInvalidDataException">
    /// Thrown when the instance does not pass validation.
    /// </exception>
    /// </summary>
    public override void Validate()
    {
        if (this.Value == null)
        {
            throw new TurbopufferInvalidDataException(
                "Data did not match any variant of OperationResult"
            );
        }
        this.Switch((success) => success.Validate(), (error) => error.Validate());
    }

    public virtual bool Equals(OperationResult? other) =>
        other != null
        && this.VariantIndex() == other.VariantIndex()
        && JsonElement.DeepEquals(this.Json, other.Json);

    public override int GetHashCode()
    {
        return 0;
    }

    public override string ToString() =>
        JsonSerializer.Serialize(
            FriendlyJsonPrinter.PrintValue(this.Json),
            ModelBase.ToStringSerializerOptions
        );

    int VariantIndex()
    {
        return this.Value switch
        {
            OperationResultSuccess _ => 0,
            OperationResultError _ => 1,
            _ => -1,
        };
    }
}

sealed class OperationResultConverter : JsonConverter<OperationResult>
{
    public override OperationResult? Read(
        ref Utf8JsonReader reader,
        Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        var element = JsonSerializer.Deserialize<JsonElement>(ref reader, options);
        try
        {
            var deserialized = JsonSerializer.Deserialize<OperationResultError>(element, options);
            if (deserialized != null)
            {
                deserialized.Validate();
                return new(deserialized, element);
            }
        }
        catch (Exception e) when (e is JsonException || e is TurbopufferInvalidDataException)
        {
            // ignore
        }

        try
        {
            var deserialized = JsonSerializer.Deserialize<OperationResultSuccess>(element, options);
            if (deserialized != null)
            {
                deserialized.Validate();
                return new(deserialized, element);
            }
        }
        catch (Exception e) when (e is JsonException || e is TurbopufferInvalidDataException)
        {
            // ignore
        }

        return new(element);
    }

    public override void Write(
        Utf8JsonWriter writer,
        OperationResult value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(writer, value.Json, options);
    }
}

/// <summary>
/// The operation succeeded.
/// </summary>
[JsonConverter(typeof(JsonModelConverter<OperationResultSuccess, OperationResultSuccessFromRaw>))]
public sealed record class OperationResultSuccess : JsonModel
{
    /// <summary>
    /// The response body for the operation. Its shape depends on the operation type.
    /// </summary>
    public required JsonElement Success
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotAbsentElement("success");
        }
        init { this._rawData.Set("success", value); }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        _ = this.Success;
    }

    public OperationResultSuccess() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public OperationResultSuccess(OperationResultSuccess operationResultSuccess)
        : base(operationResultSuccess) { }
#pragma warning restore CS8618

    public OperationResultSuccess(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    OperationResultSuccess(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="OperationResultSuccessFromRaw.FromRawUnchecked"/>
    public static OperationResultSuccess FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }

    [SetsRequiredMembers]
    public OperationResultSuccess(JsonElement success)
        : this()
    {
        this.Success = success;
    }
}

class OperationResultSuccessFromRaw : IFromRawJson<OperationResultSuccess>
{
    /// <inheritdoc/>
    public OperationResultSuccess FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => OperationResultSuccess.FromRawUnchecked(rawData);
}

/// <summary>
/// The operation failed.
/// </summary>
[JsonConverter(typeof(JsonModelConverter<OperationResultError, OperationResultErrorFromRaw>))]
public sealed record class OperationResultError : JsonModel
{
    /// <summary>
    /// The error of an asynchronous operation that failed.
    /// </summary>
    public required OperationError Error
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<OperationError>("error");
        }
        init { this._rawData.Set("error", value); }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        this.Error.Validate();
    }

    public OperationResultError() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public OperationResultError(OperationResultError operationResultError)
        : base(operationResultError) { }
#pragma warning restore CS8618

    public OperationResultError(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    OperationResultError(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="OperationResultErrorFromRaw.FromRawUnchecked"/>
    public static OperationResultError FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }

    [SetsRequiredMembers]
    public OperationResultError(OperationError error)
        : this()
    {
        this.Error = error;
    }
}

class OperationResultErrorFromRaw : IFromRawJson<OperationResultError>
{
    /// <inheritdoc/>
    public OperationResultError FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => OperationResultError.FromRawUnchecked(rawData);
}
