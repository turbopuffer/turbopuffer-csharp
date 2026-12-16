using System;
using System.Collections;
using System.Collections.Frozen;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Text.Json;
using System.Text.Json.Serialization;
using Turbopuffer.Core;
using Turbopuffer.Exceptions;

namespace Turbopuffer.Models.Namespaces;

/// <summary>
/// A list of documents in columnar format. Each key is a column name, mapped to an
/// array of values for that column.
/// </summary>
[JsonConverter(typeof(JsonModelConverter<Columns, ColumnsFromRaw>))]
public sealed record class Columns : JsonModel
{
    /// <summary>
    /// Gets the raw values for an arbitrary column (including <c>id</c> and
    /// <c>vector</c>), or
    /// <c>null</c> if the column is absent.
    /// </summary>
    public IReadOnlyList<JsonElement>? this[string column]
    {
        get
        {
            this._rawData.Freeze();
            if (!this.RawData.TryGetValue(column, out var element))
            {
                return null;
            }
            if (element.ValueKind != JsonValueKind.Array)
            {
                return null;
            }
            return [.. element.EnumerateArray()];
        }
    }

    /// <summary>
    /// Gets the values of a column, deserialized as a list of
    /// <typeparamref name="T"/>.
    /// </summary>
    /// <exception cref="KeyNotFoundException">
    /// Thrown when the column is absent.
    /// </exception>
    /// <exception cref="TurbopufferInvalidDataException">
    /// Thrown when the column is not an array or its values cannot be
    /// deserialized as <typeparamref name="T"/>.
    /// </exception>
    public IReadOnlyList<T> Get<T>(string column)
    {
        if (!this.TryGet<T>(column, out var values))
        {
            throw new KeyNotFoundException($"'{column}' is not present");
        }
        return values;
    }

    /// <summary>
    /// Tries to get the values of a column, deserialized as a list of
    /// <typeparamref name="T"/>. Returns <c>false</c> if the column is absent.
    /// </summary>
    /// <exception cref="TurbopufferInvalidDataException">
    /// Thrown when the column is present but is not an array or its values
    /// cannot be deserialized as <typeparamref name="T"/>.
    /// </exception>
    public bool TryGet<T>(string column, [MaybeNullWhen(false)] out IReadOnlyList<T> values)
    {
        if (!this.RawData.TryGetValue(column, out var element))
        {
            values = default;
            return false;
        }
        if (element.ValueKind != JsonValueKind.Array)
        {
            throw new TurbopufferInvalidDataException($"'{column}' must be an array");
        }
        try
        {
            values = JsonSerializer.Deserialize<List<T>>(element, ModelBase.SerializerOptions)!;
            return true;
        }
        catch (JsonException e)
        {
            throw new TurbopufferInvalidDataException(
                $"'{column}' values must be of type {typeof(T).FullName}",
                e
            );
        }
    }

    /// <summary>
    /// Sets the values for an arbitrary column, serializing each value to JSON.
    /// Mirrors <see cref="Row.Set{T}(string, T)"/> for columnar writes. Use
    /// <c>T</c> of <c>object?</c> for mixed or nullable columns, or
    /// <c>JsonElement</c> to set pre-serialized raw values.
    /// </summary>
    public Columns SetColumn<T>(string column, IEnumerable<T> values)
    {
        this._rawData.Set<ImmutableArray<JsonElement>>(
            column,
            [
                .. values.Select(value =>
                    JsonSerializer.SerializeToElement(value, ModelBase.SerializerOptions)
                ),
            ]
        );
        return this;
    }

    /// <summary>
    /// Sets a vector column (e.g. <c>vector</c>), encoding each vector as a base64
    /// string of its little-endian f32 bytes (see <see cref="Vectors.Encode"/>),
    /// which is smaller and faster to serialize than arrays of numbers. A
    /// <c>null</c> vector is written as JSON <c>null</c>.
    /// </summary>
    public Columns SetVectorColumn(string column, IEnumerable<float[]?> vectors) =>
        this.SetColumn(
            column,
            vectors.Select(vector =>
                vector == null
                    ? JsonSerializer.SerializeToElement<string?>(null)
                    : JsonSerializer.SerializeToElement(Vectors.Encode(vector))
            )
        );

    /// <summary>
    /// Gets a vector column (e.g. <c>vector</c>), decoding each value from either a
    /// base64 string, as returned by queries with
    /// <c>VectorEncoding = VectorEncoding.Base64</c>, or an array of numbers. JSON
    /// <c>null</c> values are returned as <c>null</c>.
    /// </summary>
    /// <param name="dtype">The type of the vector attribute, which determines how
    /// base64 strings are decoded.</param>
    /// <exception cref="KeyNotFoundException">
    /// Thrown when the column is absent.
    /// </exception>
    /// <exception cref="TurbopufferInvalidDataException">
    /// Thrown when the column isn't an array, or a value isn't a valid vector.
    /// </exception>
    public IReadOnlyList<float[]?> GetVectorColumn(
        string column,
        VectorDType dtype = VectorDType.F32
    ) =>
        [
            .. this.Get<JsonElement>(column)
                .Select(element =>
                    element.ValueKind == JsonValueKind.Null
                        ? null
                        : Row.DecodeVector(column, element, dtype)
                ),
        ];

    /// <summary>
    /// A raw map of JSON values with no enforced shape, so validation is always
    /// successful.
    /// </summary>
    public override void Validate() { }

    public Columns() { }

    public Columns(Columns columns)
        : base(columns) { }

    public Columns(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }

    Columns(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }

    /// <inheritdoc cref="ColumnsFromRaw.FromRawUnchecked"/>
    public static Columns FromRawUnchecked(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class ColumnsFromRaw : IFromRawJson<Columns>
{
    /// <inheritdoc/>
    public Columns FromRawUnchecked(IReadOnlyDictionary<string, JsonElement> rawData) =>
        Columns.FromRawUnchecked(rawData);
}

/// <summary>
/// An identifier for a document: a raw, unvalidated JSON value (mirrors
/// turbopuffer-java's <c>typealias Id = JsonValue</c>).
/// </summary>
[JsonConverter(typeof(IDConverter))]
public sealed record class ID : ModelBase
{
    readonly JsonElement _element;

    /// <summary>
    /// The raw JSON value backing this identifier.
    /// </summary>
    public JsonElement Json => this._element;

    public ID(JsonElement element)
    {
        this._element = element.Clone();
    }

    public ID(string value)
        : this(JsonSerializer.SerializeToElement(value, ModelBase.SerializerOptions)) { }

    public ID(long value)
        : this(JsonSerializer.SerializeToElement(value, ModelBase.SerializerOptions)) { }

    public ID(Guid value)
        : this(JsonSerializer.SerializeToElement(value, ModelBase.SerializerOptions)) { }

    public static implicit operator ID(string value) => new(value);

    public static implicit operator ID(long value) => new(value);

    public static implicit operator ID(Guid value) => new(value);

    /// <summary>
    /// A raw JSON value has no enforced shape, so validation is always successful.
    /// </summary>
    public override void Validate() { }

    public bool Equals(ID? other) =>
        other != null && JsonElement.DeepEquals(this._element, other._element);

    public override int GetHashCode() => 0;

    public override string ToString() =>
        JsonSerializer.Serialize(
            FriendlyJsonPrinter.PrintValue(this._element),
            ModelBase.ToStringSerializerOptions
        );
}

sealed class IDConverter : JsonConverter<ID>
{
    public override ID? Read(
        ref Utf8JsonReader reader,
        Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return new(JsonSerializer.Deserialize<JsonElement>(ref reader, options));
    }

    public override void Write(Utf8JsonWriter writer, ID value, JsonSerializerOptions options)
    {
        JsonSerializer.Serialize(writer, value.Json, options);
    }
}

/// <summary>
/// A single document, in a row-based format. A raw string-keyed map of JSON
/// values (mirrors turbopuffer-java's <c>Row : LinkedHashMap</c>).
/// </summary>
[JsonConverter(typeof(JsonModelConverter<Row, RowFromRaw>))]
public sealed record class Row : JsonModel, IEnumerable<KeyValuePair<string, JsonElement>>
{
    /// <summary>
    /// Gets or sets the raw JSON value for an arbitrary key, or <c>null</c> if the
    /// key is absent.
    /// </summary>
    public JsonElement? this[string key]
    {
        get
        {
            this._rawData.Freeze();
            if (!this.RawData.TryGetValue(key, out var element))
            {
                return null;
            }
            return element;
        }
        init
        {
            if (value == null)
            {
                return;
            }

            this._rawData.Set(key, value.Value);
        }
    }

    /// <summary>
    /// Gets the value for the given key, deserialized as
    /// <typeparamref name="T"/>.
    /// </summary>
    /// <exception cref="KeyNotFoundException">
    /// Thrown when the key is absent.
    /// </exception>
    /// <exception cref="TurbopufferInvalidDataException">
    /// Thrown when the value cannot be deserialized as
    /// <typeparamref name="T"/>.
    /// </exception>
    public T Get<T>(string key)
    {
        if (!this.TryGet<T>(key, out var value))
        {
            throw new KeyNotFoundException($"'{key}' is not present");
        }
        return value;
    }

    /// <summary>
    /// Tries to get the value for the given key, deserialized as
    /// <typeparamref name="T"/>. Returns <c>false</c> if the key is absent.
    /// </summary>
    /// <exception cref="TurbopufferInvalidDataException">
    /// Thrown when the key is present but its value cannot be deserialized as
    /// <typeparamref name="T"/>.
    /// </exception>
    public bool TryGet<T>(string key, [MaybeNullWhen(false)] out T value)
    {
        if (!this.RawData.TryGetValue(key, out var element))
        {
            value = default;
            return false;
        }
        try
        {
            value = JsonSerializer.Deserialize<T>(element, ModelBase.SerializerOptions)!;
            return true;
        }
        catch (JsonException e)
        {
            throw new TurbopufferInvalidDataException(
                $"'{key}' must be of type {typeof(T).FullName}",
                e
            );
        }
    }

    /// <summary>
    /// Adds or replaces the entry for the given key, wrapping the value as a JSON
    /// value.
    /// </summary>
    public Row Set<T>(string key, T value)
    {
        this._rawData.Set(key, value);
        return this;
    }

    /// <summary>
    /// Sets a vector attribute, encoded as a base64 string of its little-endian f32
    /// bytes (see <see cref="Vectors.Encode"/>), which is smaller and faster to
    /// serialize than an array of numbers.
    /// </summary>
    public Row SetVector(string key, ReadOnlySpan<float> vector) =>
        this.Set(key, Vectors.Encode(vector));

    /// <summary>
    /// Sets the <c>vector</c> attribute. See
    /// <see cref="SetVector(string, ReadOnlySpan{float})"/>.
    /// </summary>
    public Row SetVector(ReadOnlySpan<float> vector) => this.SetVector("vector", vector);

    /// <summary>
    /// Gets a vector attribute, decoding it from either a base64 string, as returned
    /// by queries with <c>VectorEncoding = VectorEncoding.Base64</c>, or an array of
    /// numbers.
    /// </summary>
    /// <param name="dtype">The type of the vector attribute, which determines how a
    /// base64 string is decoded.</param>
    /// <exception cref="KeyNotFoundException">
    /// Thrown when the key is absent.
    /// </exception>
    /// <exception cref="TurbopufferInvalidDataException">
    /// Thrown when the value isn't a valid vector.
    /// </exception>
    public float[] GetVector(string key, VectorDType dtype = VectorDType.F32)
    {
        if (!this.RawData.TryGetValue(key, out var element))
        {
            throw new KeyNotFoundException($"'{key}' is not present");
        }
        return DecodeVector(key, element, dtype);
    }

    /// <summary>
    /// Gets the <c>vector</c> attribute. See
    /// <see cref="GetVector(string, VectorDType)"/>.
    /// </summary>
    public float[] GetVector(VectorDType dtype = VectorDType.F32) =>
        this.GetVector("vector", dtype);

    internal static float[] DecodeVector(string key, JsonElement element, VectorDType dtype)
    {
        try
        {
            return Vectors.Decode(element, dtype);
        }
        catch (FormatException e)
        {
            throw new TurbopufferInvalidDataException($"'{key}' must be a vector: {e.Message}", e);
        }
    }

    /// <summary>
    /// Returns whether the row contains an entry for the given key.
    /// </summary>
    public bool ContainsKey(string key) => this.RawData.ContainsKey(key);

    /// <summary>
    /// The keys present in the row.
    /// </summary>
    public IEnumerable<string> Keys => this.RawData.Keys;

    /// <inheritdoc/>
    public IEnumerator<KeyValuePair<string, JsonElement>> GetEnumerator() =>
        this.RawData.GetEnumerator();

    IEnumerator IEnumerable.GetEnumerator() => this.GetEnumerator();

    /// <summary>
    /// A row is a raw map of JSON values with no enforced shape, so validation is
    /// always successful.
    /// </summary>
    public override void Validate() { }

    public Row() { }

    public Row(Row row)
        : base(row) { }

    public Row(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }

    Row(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }

    /// <inheritdoc cref="RowFromRaw.FromRawUnchecked"/>
    public static Row FromRawUnchecked(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class RowFromRaw : IFromRawJson<Row>
{
    /// <inheritdoc/>
    public Row FromRawUnchecked(IReadOnlyDictionary<string, JsonElement> rawData) =>
        Row.FromRawUnchecked(rawData);
}
