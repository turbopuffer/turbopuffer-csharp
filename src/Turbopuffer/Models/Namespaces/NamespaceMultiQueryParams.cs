using System;
using System.Collections.Frozen;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Diagnostics.CodeAnalysis;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text.Json;
using System.Text.Json.Serialization;
using Turbopuffer.Core;
using Turbopuffer.Exceptions;

namespace Turbopuffer.Models.Namespaces;

/// <summary>
/// Run multiple queries against a namespace concurrently, such as for a hybrid search.
/// Returns each query's results separately, or a single combined list when `rerank_by`
/// is set. See https://turbopuffer.com/docs/query#multi-queries.
///
/// <para>NOTE: Do not inherit from this type outside the SDK unless you're okay with
/// breaking changes in non-major versions. We may add new methods in the future that
/// cause existing derived classes to break.</para>
/// </summary>
public record class NamespaceMultiQueryParams : ParamsBase
{
    readonly JsonDictionary _rawBodyData = new();
    public IReadOnlyDictionary<string, JsonElement> RawBodyData
    {
        get { return this._rawBodyData.Freeze(); }
    }

    public string? Namespace { get; init; }

    /// <summary>
    /// The queries to run. Each query has the same parameters as a single query.
    /// </summary>
    public required IReadOnlyList<Query> Queries
    {
        get
        {
            this._rawBodyData.Freeze();
            return this._rawBodyData.GetNotNullStruct<ImmutableArray<Query>>("queries");
        }
        init
        {
            this._rawBodyData.Set<ImmutableArray<Query>>(
                "queries",
                ImmutableArray.ToImmutableArray(value)
            );
        }
    }

    /// <summary>
    /// The consistency level for a query.
    /// </summary>
    public NamespaceMultiQueryParamsConsistency? Consistency
    {
        get
        {
            this._rawBodyData.Freeze();
            return this._rawBodyData.GetNullableClass<NamespaceMultiQueryParamsConsistency>(
                "consistency"
            );
        }
        init
        {
            if (value == null)
            {
                return;
            }

            this._rawBodyData.Set("consistency", value);
        }
    }

    /// <summary>
    /// Limits the total number of reranked documents returned.
    /// </summary>
    public NamespaceMultiQueryParamsLimit? Limit
    {
        get
        {
            this._rawBodyData.Freeze();
            return this._rawBodyData.GetNullableClass<NamespaceMultiQueryParamsLimit>("limit");
        }
        init
        {
            if (value == null)
            {
                return;
            }

            this._rawBodyData.Set("limit", value);
        }
    }

    /// <summary>
    /// Number of reranked documents to skip before returning results. Requires `rerank_by`
    /// and `limit`.
    /// </summary>
    public long? Offset
    {
        get
        {
            this._rawBodyData.Freeze();
            return this._rawBodyData.GetNullableStruct<long>("offset");
        }
        init
        {
            if (value == null)
            {
                return;
            }

            this._rawBodyData.Set("offset", value);
        }
    }

    /// <summary>
    /// How to combine the rows returned by each sub-query into a single ranked list.
    /// </summary>
    public JsonElement? RerankBy
    {
        get
        {
            this._rawBodyData.Freeze();
            return this._rawBodyData.GetNullableStruct<JsonElement>("rerank_by");
        }
        init
        {
            if (value == null)
            {
                return;
            }

            this._rawBodyData.Set("rerank_by", value);
        }
    }

    /// <summary>
    /// The encoding to use for vectors in the response. Defaults to `float`.
    /// </summary>
    public ApiEnum<string, VectorEncoding>? VectorEncoding
    {
        get
        {
            this._rawBodyData.Freeze();
            return this._rawBodyData.GetNullableClass<ApiEnum<string, VectorEncoding>>(
                "vector_encoding"
            );
        }
        init
        {
            if (value == null)
            {
                return;
            }

            this._rawBodyData.Set("vector_encoding", value);
        }
    }

    public NamespaceMultiQueryParams() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public NamespaceMultiQueryParams(NamespaceMultiQueryParams namespaceMultiQueryParams)
        : base(namespaceMultiQueryParams)
    {
        this.Namespace = namespaceMultiQueryParams.Namespace;

        this._rawBodyData = new(namespaceMultiQueryParams._rawBodyData);
    }
#pragma warning restore CS8618

    public NamespaceMultiQueryParams(
        IReadOnlyDictionary<string, JsonElement> rawHeaderData,
        IReadOnlyDictionary<string, JsonElement> rawQueryData,
        IReadOnlyDictionary<string, JsonElement> rawBodyData
    )
    {
        this._rawHeaderData = new(rawHeaderData);
        this._rawQueryData = new(rawQueryData);
        this._rawBodyData = new(rawBodyData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    NamespaceMultiQueryParams(
        FrozenDictionary<string, JsonElement> rawHeaderData,
        FrozenDictionary<string, JsonElement> rawQueryData,
        FrozenDictionary<string, JsonElement> rawBodyData,
        string namespace_
    )
    {
        this._rawHeaderData = new(rawHeaderData);
        this._rawQueryData = new(rawQueryData);
        this._rawBodyData = new(rawBodyData);
        this.Namespace = namespace_;
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="IFromRawJson{T}.FromRawUnchecked"/>
    public static NamespaceMultiQueryParams FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawHeaderData,
        IReadOnlyDictionary<string, JsonElement> rawQueryData,
        IReadOnlyDictionary<string, JsonElement> rawBodyData,
        string namespace_
    )
    {
        return new(
            FrozenDictionary.ToFrozenDictionary(rawHeaderData),
            FrozenDictionary.ToFrozenDictionary(rawQueryData),
            FrozenDictionary.ToFrozenDictionary(rawBodyData),
            namespace_
        );
    }

    public override string ToString() =>
        JsonSerializer.Serialize(
            FriendlyJsonPrinter.PrintValue(
                new Dictionary<string, JsonElement>()
                {
                    ["Namespace"] = JsonSerializer.SerializeToElement(this.Namespace),
                    ["HeaderData"] = FriendlyJsonPrinter.PrintValue(
                        JsonSerializer.SerializeToElement(this._rawHeaderData.Freeze())
                    ),
                    ["QueryData"] = FriendlyJsonPrinter.PrintValue(
                        JsonSerializer.SerializeToElement(this._rawQueryData.Freeze())
                    ),
                    ["BodyData"] = FriendlyJsonPrinter.PrintValue(this._rawBodyData.Freeze()),
                }
            ),
            ModelBase.ToStringSerializerOptions
        );

    public virtual bool Equals(NamespaceMultiQueryParams? other)
    {
        if (other == null)
        {
            return false;
        }
        return (this.Namespace?.Equals(other.Namespace) ?? other.Namespace == null)
            && this._rawHeaderData.Equals(other._rawHeaderData)
            && this._rawQueryData.Equals(other._rawQueryData)
            && this._rawBodyData.Equals(other._rawBodyData);
    }

    public override Uri Url(ClientOptions options)
    {
        var queryString = this.QueryString(options);
        return new UriBuilder(
            options.BaseUrl.ToString().TrimEnd('/')
                + string.Format("/v2/namespaces/{0}/query", this.Namespace)
        )
        {
            Query = string.IsNullOrEmpty(queryString)
                ? "stainless_overload=multiQuery"
                : ("stainless_overload=multiQuery&" + queryString),
        }.Uri;
    }

    internal override string RelativeUrl(ClientOptions options) =>
        string.Format("/v2/namespaces/{0}/query", this.Namespace)
        + "?stainless_overload=multiQuery";

    internal override HttpContent? BodyContent()
    {
        return new ByteArrayContent(
            JsonSerializer.SerializeToUtf8Bytes(this.RawBodyData, ModelBase.SerializerOptions)
        )
        {
            Headers =
            {
                ContentType = new MediaTypeHeaderValue("application/json") { CharSet = "utf-8" },
            },
        };
    }

    internal override void AddHeadersToRequest(HttpRequestMessage request, ClientOptions options)
    {
        ParamsBase.AddDefaultHeaders(request, options);
        foreach (var item in this.RawHeaderData)
        {
            ParamsBase.AddHeaderElementToRequest(request, item.Key, item.Value);
        }
    }

    public override int GetHashCode()
    {
        return 0;
    }
}

/// <summary>
/// Query, filter, full-text search and vector search documents.
/// </summary>
[JsonConverter(typeof(JsonModelConverter<Query, QueryFromRaw>))]
public sealed record class Query : JsonModel
{
    /// <summary>
    /// Aggregations to compute over all documents in the namespace that match the filters.
    /// </summary>
    public IReadOnlyDictionary<string, JsonElement>? AggregateBy
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<FrozenDictionary<string, JsonElement>>(
                "aggregate_by"
            );
        }
        init
        {
            if (value == null)
            {
                return;
            }

            this._rawData.Set<FrozenDictionary<string, JsonElement>?>(
                "aggregate_by",
                value == null ? null : FrozenDictionary.ToFrozenDictionary(value)
            );
        }
    }

    /// <summary>
    /// Computes additional values on documents returned by a query. Each key is
    /// the name of the computed attribute; each value is an expression describing
    /// how to compute it.
    /// </summary>
    public IReadOnlyDictionary<string, JsonElement>? ComputeAttributes
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<FrozenDictionary<string, JsonElement>>(
                "compute_attributes"
            );
        }
        init
        {
            if (value == null)
            {
                return;
            }

            this._rawData.Set<FrozenDictionary<string, JsonElement>?>(
                "compute_attributes",
                value == null ? null : FrozenDictionary.ToFrozenDictionary(value)
            );
        }
    }

    /// <summary>
    /// A function used to calculate vector similarity.
    /// </summary>
    public ApiEnum<string, DistanceMetric>? DistanceMetric
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<ApiEnum<string, DistanceMetric>>(
                "distance_metric"
            );
        }
        init
        {
            if (value == null)
            {
                return;
            }

            this._rawData.Set("distance_metric", value);
        }
    }

    /// <summary>
    /// List of attribute names to exclude from the response. All other attributes
    /// will be included in the response.
    /// </summary>
    public IReadOnlyList<string>? ExcludeAttributes
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<ImmutableArray<string>>("exclude_attributes");
        }
        init
        {
            if (value == null)
            {
                return;
            }

            this._rawData.Set<ImmutableArray<string>?>(
                "exclude_attributes",
                value == null ? null : ImmutableArray.ToImmutableArray(value)
            );
        }
    }

    /// <summary>
    /// Exact filters for attributes to refine search results for. Think of it as
    /// a SQL WHERE clause.
    /// </summary>
    public JsonElement? Filters
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<JsonElement>("filters");
        }
        init
        {
            if (value == null)
            {
                return;
            }

            this._rawData.Set("filters", value);
        }
    }

    /// <summary>
    /// Groups documents by the specified attributes (the "group key") before computing
    /// aggregates. Aggregates are computed separately for each group.
    /// </summary>
    public IReadOnlyList<JsonElement>? GroupBy
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<ImmutableArray<JsonElement>>("group_by");
        }
        init
        {
            if (value == null)
            {
                return;
            }

            this._rawData.Set<ImmutableArray<JsonElement>?>(
                "group_by",
                value == null ? null : ImmutableArray.ToImmutableArray(value)
            );
        }
    }

    /// <summary>
    /// Whether to include attributes in the response.
    /// </summary>
    public IncludeAttributes? IncludeAttributes
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<IncludeAttributes>("include_attributes");
        }
        init
        {
            if (value == null)
            {
                return;
            }

            this._rawData.Set("include_attributes", value);
        }
    }

    /// <summary>
    /// Limits the documents returned. Either a total, or an object that can also
    /// limit how many documents share the same attribute values. With a model `rerank_by`,
    /// sets how many candidates to retrieve before reranking.
    /// </summary>
    public QueryLimit? Limit
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<QueryLimit>("limit");
        }
        init
        {
            if (value == null)
            {
                return;
            }

            this._rawData.Set("limit", value);
        }
    }

    /// <summary>
    /// Maximum vector distance for returned results (inclusive). Documents with a
    /// distance greater than `max_distance` are excluded. Supported only in v2 vector queries.
    /// </summary>
    public double? MaxDistance
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<double>("max_distance");
        }
        init
        {
            if (value == null)
            {
                return;
            }

            this._rawData.Set("max_distance", value);
        }
    }

    /// <summary>
    /// Number of documents to skip before returning results. Supported only in v2
    /// queries with an explicit `rank_by` and `top_k` or `limit`.
    /// </summary>
    public long? Offset
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<long>("offset");
        }
        init
        {
            if (value == null)
            {
                return;
            }

            this._rawData.Set("offset", value);
        }
    }

    /// <summary>
    /// How to rank the documents in the namespace.
    /// </summary>
    public JsonElement? RankBy
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<JsonElement>("rank_by");
        }
        init
        {
            if (value == null)
            {
                return;
            }

            this._rawData.Set("rank_by", value);
        }
    }

    /// <summary>
    /// Alias for `limit.total`. The number of results to return.
    /// </summary>
    public long? TopK
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<long>("top_k");
        }
        init
        {
            if (value == null)
            {
                return;
            }

            this._rawData.Set("top_k", value);
        }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        _ = this.AggregateBy;
        _ = this.ComputeAttributes;
        this.DistanceMetric?.Validate();
        _ = this.ExcludeAttributes;
        _ = this.Filters;
        _ = this.GroupBy;
        this.IncludeAttributes?.Validate();
        this.Limit?.Validate();
        _ = this.MaxDistance;
        _ = this.Offset;
        _ = this.RankBy;
        _ = this.TopK;
    }

    public Query() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public Query(Query query)
        : base(query) { }
#pragma warning restore CS8618

    public Query(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    Query(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="QueryFromRaw.FromRawUnchecked"/>
    public static Query FromRawUnchecked(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class QueryFromRaw : IFromRawJson<Query>
{
    /// <inheritdoc/>
    public Query FromRawUnchecked(IReadOnlyDictionary<string, JsonElement> rawData) =>
        Query.FromRawUnchecked(rawData);
}

/// <summary>
/// Limits the documents returned. Either a total, or an object that can also limit
/// how many documents share the same attribute values. With a model `rerank_by`,
/// sets how many candidates to retrieve before reranking.
/// </summary>
[JsonConverter(typeof(QueryLimitConverter))]
public record class QueryLimit : ModelBase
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

    public QueryLimit(long value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public QueryLimit(NamespaceLimit value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public QueryLimit(JsonElement element)
    {
        this._element = element;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="long"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickLong(out var value)) {
    ///     // `value` is of type `long`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickLong([NotNullWhen(true)] out long? value)
    {
        value = this.Value as long?;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="NamespaceLimit"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickLimit(out var value)) {
    ///     // `value` is of type `NamespaceLimit`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickLimit([NotNullWhen(true)] out NamespaceLimit? value)
    {
        value = this.Value as NamespaceLimit;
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
    ///     (long value) =&gt; {...},
    ///     (NamespaceLimit value) =&gt; {...}
    /// );
    /// </code>
    /// </example>
    /// </summary>
    public void Switch(Action<long> @long, Action<NamespaceLimit> limit)
    {
        switch (this.Value)
        {
            case long value:
                @long(value);
                break;
            case NamespaceLimit value:
                limit(value);
                break;
            default:
                throw new TurbopufferInvalidDataException(
                    "Data did not match any variant of QueryLimit"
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
    ///     (long value) =&gt; {...},
    ///     (NamespaceLimit value) =&gt; {...}
    /// );
    /// </code>
    /// </example>
    /// </summary>
    public T Match<T>(Func<long, T> @long, Func<NamespaceLimit, T> limit)
    {
        return this.Value switch
        {
            long value => @long(value),
            NamespaceLimit value => limit(value),
            _ => throw new TurbopufferInvalidDataException(
                "Data did not match any variant of QueryLimit"
            ),
        };
    }

    public static implicit operator QueryLimit(long value) => new(value);

    public static implicit operator QueryLimit(NamespaceLimit value) => new(value);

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
                "Data did not match any variant of QueryLimit"
            );
        }
        this.Switch((_) => { }, (limit) => limit.Validate());
    }

    public virtual bool Equals(QueryLimit? other) =>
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
            long _ => 0,
            NamespaceLimit _ => 1,
            _ => -1,
        };
    }
}

sealed class QueryLimitConverter : JsonConverter<QueryLimit>
{
    public override QueryLimit? Read(
        ref Utf8JsonReader reader,
        Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        var element = JsonSerializer.Deserialize<JsonElement>(ref reader, options);
        try
        {
            var deserialized = JsonSerializer.Deserialize<NamespaceLimit>(element, options);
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
            return new(JsonSerializer.Deserialize<long>(element, options), element);
        }
        catch (Exception e) when (e is JsonException || e is TurbopufferInvalidDataException)
        {
            // ignore
        }

        return new(element);
    }

    public override void Write(
        Utf8JsonWriter writer,
        QueryLimit value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(writer, value.Json, options);
    }
}

/// <summary>
/// The consistency level for a query.
/// </summary>
[JsonConverter(typeof(NamespaceMultiQueryParamsConsistencyConverter))]
public record class NamespaceMultiQueryParamsConsistency : ModelBase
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

    public NamespaceMultiQueryParamsConsistency(
        NamespaceMultiQueryParamsConsistencyStrong value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public NamespaceMultiQueryParamsConsistency(
        NamespaceMultiQueryParamsConsistencyEventual value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public NamespaceMultiQueryParamsConsistency(JsonElement element)
    {
        this._element = element;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="NamespaceMultiQueryParamsConsistencyStrong"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickStrong(out var value)) {
    ///     // `value` is of type `NamespaceMultiQueryParamsConsistencyStrong`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickStrong(
        [NotNullWhen(true)] out NamespaceMultiQueryParamsConsistencyStrong? value
    )
    {
        value = this.Value as NamespaceMultiQueryParamsConsistencyStrong;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="NamespaceMultiQueryParamsConsistencyEventual"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickEventual(out var value)) {
    ///     // `value` is of type `NamespaceMultiQueryParamsConsistencyEventual`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickEventual(
        [NotNullWhen(true)] out NamespaceMultiQueryParamsConsistencyEventual? value
    )
    {
        value = this.Value as NamespaceMultiQueryParamsConsistencyEventual;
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
    ///     (NamespaceMultiQueryParamsConsistencyStrong value) =&gt; {...},
    ///     (NamespaceMultiQueryParamsConsistencyEventual value) =&gt; {...}
    /// );
    /// </code>
    /// </example>
    /// </summary>
    public void Switch(
        Action<NamespaceMultiQueryParamsConsistencyStrong> strong,
        Action<NamespaceMultiQueryParamsConsistencyEventual> eventual
    )
    {
        switch (this.Value)
        {
            case NamespaceMultiQueryParamsConsistencyStrong value:
                strong(value);
                break;
            case NamespaceMultiQueryParamsConsistencyEventual value:
                eventual(value);
                break;
            default:
                throw new TurbopufferInvalidDataException(
                    "Data did not match any variant of NamespaceMultiQueryParamsConsistency"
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
    ///     (NamespaceMultiQueryParamsConsistencyStrong value) =&gt; {...},
    ///     (NamespaceMultiQueryParamsConsistencyEventual value) =&gt; {...}
    /// );
    /// </code>
    /// </example>
    /// </summary>
    public T Match<T>(
        Func<NamespaceMultiQueryParamsConsistencyStrong, T> strong,
        Func<NamespaceMultiQueryParamsConsistencyEventual, T> eventual
    )
    {
        return this.Value switch
        {
            NamespaceMultiQueryParamsConsistencyStrong value => strong(value),
            NamespaceMultiQueryParamsConsistencyEventual value => eventual(value),
            _ => throw new TurbopufferInvalidDataException(
                "Data did not match any variant of NamespaceMultiQueryParamsConsistency"
            ),
        };
    }

    public static implicit operator NamespaceMultiQueryParamsConsistency(
        NamespaceMultiQueryParamsConsistencyStrong value
    ) => new(value);

    public static implicit operator NamespaceMultiQueryParamsConsistency(
        NamespaceMultiQueryParamsConsistencyEventual value
    ) => new(value);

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
                "Data did not match any variant of NamespaceMultiQueryParamsConsistency"
            );
        }
        this.Switch((strong) => strong.Validate(), (eventual) => eventual.Validate());
    }

    public virtual bool Equals(NamespaceMultiQueryParamsConsistency? other) =>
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
            NamespaceMultiQueryParamsConsistencyStrong _ => 0,
            NamespaceMultiQueryParamsConsistencyEventual _ => 1,
            _ => -1,
        };
    }
}

sealed class NamespaceMultiQueryParamsConsistencyConverter
    : JsonConverter<NamespaceMultiQueryParamsConsistency>
{
    public override NamespaceMultiQueryParamsConsistency? Read(
        ref Utf8JsonReader reader,
        Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        var element = JsonSerializer.Deserialize<JsonElement>(ref reader, options);
        string? level;
        try
        {
            level = element.GetProperty("level").GetString();
        }
        catch
        {
            level = null;
        }

        switch (level)
        {
            case "strong":
            {
                try
                {
                    var deserialized =
                        JsonSerializer.Deserialize<NamespaceMultiQueryParamsConsistencyStrong>(
                            element,
                            options
                        );
                    if (deserialized != null)
                    {
                        return new(deserialized, element);
                    }
                }
                catch (JsonException)
                {
                    // ignore
                }

                return new(element);
            }
            case "eventual":
            {
                try
                {
                    var deserialized =
                        JsonSerializer.Deserialize<NamespaceMultiQueryParamsConsistencyEventual>(
                            element,
                            options
                        );
                    if (deserialized != null)
                    {
                        return new(deserialized, element);
                    }
                }
                catch (JsonException)
                {
                    // ignore
                }

                return new(element);
            }
            default:
            {
                return new NamespaceMultiQueryParamsConsistency(element);
            }
        }
    }

    public override void Write(
        Utf8JsonWriter writer,
        NamespaceMultiQueryParamsConsistency value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(writer, value.Json, options);
    }
}

/// <summary>
/// Strong consistency. Requires a round-trip to object storage to fetch the latest writes.
/// </summary>
[JsonConverter(typeof(NamespaceMultiQueryParamsConsistencyStrongConverter))]
public record class NamespaceMultiQueryParamsConsistencyStrong
{
    public JsonElement Element { get; private init; }

    public NamespaceMultiQueryParamsConsistencyStrong()
    {
        Element = JsonSerializer.Deserialize<JsonElement>(
            """
            {
              "level": "strong"
            }
            """
        );
    }

    internal NamespaceMultiQueryParamsConsistencyStrong(JsonElement element)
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
        if (this != new NamespaceMultiQueryParamsConsistencyStrong())
        {
            throw new TurbopufferInvalidDataException(
                "Invalid value given for 'NamespaceMultiQueryParamsConsistencyStrong'"
            );
        }
    }

    public override int GetHashCode()
    {
        return 0;
    }

    public virtual bool Equals(NamespaceMultiQueryParamsConsistencyStrong? other)
    {
        if (other == null)
        {
            return false;
        }

        return JsonElement.DeepEquals(this.Element, other.Element);
    }
}

class NamespaceMultiQueryParamsConsistencyStrongConverter
    : JsonConverter<NamespaceMultiQueryParamsConsistencyStrong>
{
    public override NamespaceMultiQueryParamsConsistencyStrong? Read(
        ref Utf8JsonReader reader,
        Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return new(JsonSerializer.Deserialize<JsonElement>(ref reader, options));
    }

    public override void Write(
        Utf8JsonWriter writer,
        NamespaceMultiQueryParamsConsistencyStrong value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(writer, value.Element, options);
    }
}

/// <summary>
/// Eventual consistency. Does not require a round-trip to object storage, but may
/// not see the latest writes.
/// </summary>
[JsonConverter(
    typeof(JsonModelConverter<
        NamespaceMultiQueryParamsConsistencyEventual,
        NamespaceMultiQueryParamsConsistencyEventualFromRaw
    >)
)]
public sealed record class NamespaceMultiQueryParamsConsistencyEventual : JsonModel
{
    public JsonElement Level
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<JsonElement>("level");
        }
        init { this._rawData.Set("level", value); }
    }

    /// <summary>
    /// How long the query may reuse the node's cached view of the namespace before
    /// refreshing it from object storage. Defaults to 60.
    /// </summary>
    public long? MaxStalenessSeconds
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<long>("max_staleness_seconds");
        }
        init
        {
            if (value == null)
            {
                return;
            }

            this._rawData.Set("max_staleness_seconds", value);
        }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        if (!JsonElement.DeepEquals(this.Level, JsonSerializer.SerializeToElement("eventual")))
        {
            throw new TurbopufferInvalidDataException("Invalid value given for constant");
        }
        _ = this.MaxStalenessSeconds;
    }

    public NamespaceMultiQueryParamsConsistencyEventual()
    {
        this.Level = JsonSerializer.SerializeToElement("eventual");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public NamespaceMultiQueryParamsConsistencyEventual(
        NamespaceMultiQueryParamsConsistencyEventual namespaceMultiQueryParamsConsistencyEventual
    )
        : base(namespaceMultiQueryParamsConsistencyEventual) { }
#pragma warning restore CS8618

    public NamespaceMultiQueryParamsConsistencyEventual(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);

        this.Level = JsonSerializer.SerializeToElement("eventual");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    NamespaceMultiQueryParamsConsistencyEventual(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="NamespaceMultiQueryParamsConsistencyEventualFromRaw.FromRawUnchecked"/>
    public static NamespaceMultiQueryParamsConsistencyEventual FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class NamespaceMultiQueryParamsConsistencyEventualFromRaw
    : IFromRawJson<NamespaceMultiQueryParamsConsistencyEventual>
{
    /// <inheritdoc/>
    public NamespaceMultiQueryParamsConsistencyEventual FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => NamespaceMultiQueryParamsConsistencyEventual.FromRawUnchecked(rawData);
}

/// <summary>
/// Limits the total number of reranked documents returned.
/// </summary>
[JsonConverter(typeof(NamespaceMultiQueryParamsLimitConverter))]
public record class NamespaceMultiQueryParamsLimit : ModelBase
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

    public NamespaceMultiQueryParamsLimit(long value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public NamespaceMultiQueryParamsLimit(RerankLimit value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public NamespaceMultiQueryParamsLimit(JsonElement element)
    {
        this._element = element;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="long"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickLong(out var value)) {
    ///     // `value` is of type `long`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickLong([NotNullWhen(true)] out long? value)
    {
        value = this.Value as long?;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="RerankLimit"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickRerank(out var value)) {
    ///     // `value` is of type `RerankLimit`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickRerank([NotNullWhen(true)] out RerankLimit? value)
    {
        value = this.Value as RerankLimit;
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
    ///     (long value) =&gt; {...},
    ///     (RerankLimit value) =&gt; {...}
    /// );
    /// </code>
    /// </example>
    /// </summary>
    public void Switch(Action<long> @long, Action<RerankLimit> rerank)
    {
        switch (this.Value)
        {
            case long value:
                @long(value);
                break;
            case RerankLimit value:
                rerank(value);
                break;
            default:
                throw new TurbopufferInvalidDataException(
                    "Data did not match any variant of NamespaceMultiQueryParamsLimit"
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
    ///     (long value) =&gt; {...},
    ///     (RerankLimit value) =&gt; {...}
    /// );
    /// </code>
    /// </example>
    /// </summary>
    public T Match<T>(Func<long, T> @long, Func<RerankLimit, T> rerank)
    {
        return this.Value switch
        {
            long value => @long(value),
            RerankLimit value => rerank(value),
            _ => throw new TurbopufferInvalidDataException(
                "Data did not match any variant of NamespaceMultiQueryParamsLimit"
            ),
        };
    }

    public static implicit operator NamespaceMultiQueryParamsLimit(long value) => new(value);

    public static implicit operator NamespaceMultiQueryParamsLimit(RerankLimit value) => new(value);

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
                "Data did not match any variant of NamespaceMultiQueryParamsLimit"
            );
        }
        this.Switch((_) => { }, (rerank) => rerank.Validate());
    }

    public virtual bool Equals(NamespaceMultiQueryParamsLimit? other) =>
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
            long _ => 0,
            RerankLimit _ => 1,
            _ => -1,
        };
    }
}

sealed class NamespaceMultiQueryParamsLimitConverter : JsonConverter<NamespaceMultiQueryParamsLimit>
{
    public override NamespaceMultiQueryParamsLimit? Read(
        ref Utf8JsonReader reader,
        Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        var element = JsonSerializer.Deserialize<JsonElement>(ref reader, options);
        try
        {
            var deserialized = JsonSerializer.Deserialize<RerankLimit>(element, options);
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
            return new(JsonSerializer.Deserialize<long>(element, options), element);
        }
        catch (Exception e) when (e is JsonException || e is TurbopufferInvalidDataException)
        {
            // ignore
        }

        return new(element);
    }

    public override void Write(
        Utf8JsonWriter writer,
        NamespaceMultiQueryParamsLimit value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(writer, value.Json, options);
    }
}
