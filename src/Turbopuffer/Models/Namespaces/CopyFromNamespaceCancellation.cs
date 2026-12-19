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
/// The response to a request to cancel a copy.
/// </summary>
[JsonConverter(typeof(CopyFromNamespaceCancellationConverter))]
public record class CopyFromNamespaceCancellation : ModelBase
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

    public CopyFromNamespaceCancellation(Accepted value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public CopyFromNamespaceCancellation(Finished value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public CopyFromNamespaceCancellation(JsonElement element)
    {
        this._element = element;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="Accepted"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickAccepted(out var value)) {
    ///     // `value` is of type `Accepted`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickAccepted([NotNullWhen(true)] out Accepted? value)
    {
        value = this.Value as Accepted;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="Finished"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickFinished(out var value)) {
    ///     // `value` is of type `Finished`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickFinished([NotNullWhen(true)] out Finished? value)
    {
        value = this.Value as Finished;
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
    ///     (Accepted value) =&gt; {...},
    ///     (Finished value) =&gt; {...}
    /// );
    /// </code>
    /// </example>
    /// </summary>
    public void Switch(Action<Accepted> accepted, Action<Finished> finished)
    {
        switch (this.Value)
        {
            case Accepted value:
                accepted(value);
                break;
            case Finished value:
                finished(value);
                break;
            default:
                throw new TurbopufferInvalidDataException(
                    "Data did not match any variant of CopyFromNamespaceCancellation"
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
    ///     (Accepted value) =&gt; {...},
    ///     (Finished value) =&gt; {...}
    /// );
    /// </code>
    /// </example>
    /// </summary>
    public T Match<T>(Func<Accepted, T> accepted, Func<Finished, T> finished)
    {
        return this.Value switch
        {
            Accepted value => accepted(value),
            Finished value => finished(value),
            _ => throw new TurbopufferInvalidDataException(
                "Data did not match any variant of CopyFromNamespaceCancellation"
            ),
        };
    }

    public static implicit operator CopyFromNamespaceCancellation(Accepted value) => new(value);

    public static implicit operator CopyFromNamespaceCancellation(Finished value) => new(value);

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
                "Data did not match any variant of CopyFromNamespaceCancellation"
            );
        }
        this.Switch((accepted) => accepted.Validate(), (finished) => finished.Validate());
    }

    public virtual bool Equals(CopyFromNamespaceCancellation? other) =>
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
            Accepted _ => 0,
            Finished _ => 1,
            _ => -1,
        };
    }
}

sealed class CopyFromNamespaceCancellationConverter : JsonConverter<CopyFromNamespaceCancellation>
{
    public override CopyFromNamespaceCancellation? Read(
        ref Utf8JsonReader reader,
        Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        var element = JsonSerializer.Deserialize<JsonElement>(ref reader, options);
        try
        {
            var deserialized = JsonSerializer.Deserialize<Finished>(element, options);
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
            var deserialized = JsonSerializer.Deserialize<Accepted>(element, options);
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
        CopyFromNamespaceCancellation value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(writer, value.Json, options);
    }
}

/// <summary>
/// The cancellation request was accepted (HTTP 202).
/// </summary>
[JsonConverter(typeof(JsonModelConverter<Accepted, AcceptedFromRaw>))]
public sealed record class Accepted : JsonModel
{
    /// <summary>
    /// The original copy token. Use it to poll for the final result.
    /// </summary>
    public required string Token
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<string>("token");
        }
        init { this._rawData.Set("token", value); }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        _ = this.Token;
    }

    public Accepted() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public Accepted(Accepted accepted)
        : base(accepted) { }
#pragma warning restore CS8618

    public Accepted(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    Accepted(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="AcceptedFromRaw.FromRawUnchecked"/>
    public static Accepted FromRawUnchecked(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }

    [SetsRequiredMembers]
    public Accepted(string token)
        : this()
    {
        this.Token = token;
    }
}

class AcceptedFromRaw : IFromRawJson<Accepted>
{
    /// <inheritdoc/>
    public Accepted FromRawUnchecked(IReadOnlyDictionary<string, JsonElement> rawData) =>
        Accepted.FromRawUnchecked(rawData);
}

/// <summary>
/// The copy had already finished (HTTP 200).
/// </summary>
[JsonConverter(typeof(FinishedConverter))]
public record class Finished
{
    public JsonElement Element { get; private init; }

    public Finished()
    {
        Element = JsonSerializer.Deserialize<JsonElement>(
            """
            {
              "status": "OK"
            }
            """
        );
    }

    internal Finished(JsonElement element)
    {
        Element = element;
    }

    /// <summary>
    /// Validates that the instance's underlying value is the expected constant.
    ///
    /// <para>This is useful for instances constructed from raw JSON data (e.g. deserialized from an API response).</para>
    ///
    /// <exception cref="TurbopufferInvalidDataException">
    /// Thrown when the instance does not pass validation.
    /// </exception>
    /// </summary>
    public void Validate()
    {
        if (this != new Finished())
        {
            throw new TurbopufferInvalidDataException("Invalid value given for 'Finished'");
        }
    }

    public override int GetHashCode()
    {
        return 0;
    }

    public virtual bool Equals(Finished? other)
    {
        if (other == null)
        {
            return false;
        }

        return JsonElement.DeepEquals(this.Element, other.Element);
    }
}

class FinishedConverter : JsonConverter<Finished>
{
    public override Finished? Read(
        ref Utf8JsonReader reader,
        Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return new(JsonSerializer.Deserialize<JsonElement>(ref reader, options));
    }

    public override void Write(Utf8JsonWriter writer, Finished value, JsonSerializerOptions options)
    {
        JsonSerializer.Serialize(writer, value.Element, options);
    }
}
