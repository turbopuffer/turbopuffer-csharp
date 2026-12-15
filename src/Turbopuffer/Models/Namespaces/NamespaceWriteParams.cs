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

namespace Turbopuffer.Models.Namespaces;

/// <summary>
/// Create, update, or delete documents. See https://turbopuffer.com/docs/write.
///
/// <para>NOTE: Do not inherit from this type outside the SDK unless you're okay with
/// breaking changes in non-major versions. We may add new methods in the future that
/// cause existing derived classes to break.</para>
/// </summary>
public record class NamespaceWriteParams : ParamsBase
{
    readonly JsonDictionary _rawBodyData = new();
    public IReadOnlyDictionary<string, JsonElement> RawBodyData
    {
        get { return this._rawBodyData.Freeze(); }
    }

    public string? Namespace { get; init; }

    /// <summary>
    /// Creates an instant, copy-on-write clone of another namespace. The destination
    /// namespace must be empty. After branching, writes to either namespace don't
    /// affect the other.
    /// </summary>
    public BranchFromNamespaceParams? BranchFromNamespace
    {
        get
        {
            this._rawBodyData.Freeze();
            return this._rawBodyData.GetNullableClass<BranchFromNamespaceParams>(
                "branch_from_namespace"
            );
        }
        init
        {
            if (value == null)
            {
                return;
            }

            this._rawBodyData.Set("branch_from_namespace", value);
        }
    }

    /// <summary>
    /// Copies all documents from another namespace into this one. The destination
    /// namespace must be empty. Either the name of a namespace in the same organization
    /// and region, or a configuration object to copy from another organization or region.
    /// </summary>
    public CopyFromNamespaceParams? CopyFromNamespace
    {
        get
        {
            this._rawBodyData.Freeze();
            return this._rawBodyData.GetNullableClass<CopyFromNamespaceParams>(
                "copy_from_namespace"
            );
        }
        init
        {
            if (value == null)
            {
                return;
            }

            this._rawBodyData.Set("copy_from_namespace", value);
        }
    }

    /// <summary>
    /// If `true`, ensures the namespace is created, even if the request writes no
    /// documents. Creating an empty namespace requires the `id` type to be declared
    /// in `schema`. If `false`, a namespace is never created, and a 404 is returned
    /// if it does not exist. If omitted, a namespace is created by the first request
    /// that writes documents.
    /// </summary>
    public bool? CreateNamespace
    {
        get
        {
            this._rawBodyData.Freeze();
            return this._rawBodyData.GetNullableStruct<bool>("create_namespace");
        }
        init
        {
            if (value == null)
            {
                return;
            }

            this._rawBodyData.Set("create_namespace", value);
        }
    }

    /// <summary>
    /// Deletes every document that matches this filter. Uses the same syntax as
    /// `filters` in a query. Applied before any other write operations in the same
    /// request. `delete_condition` doesn't apply to it.
    /// </summary>
    public JsonElement? DeleteByFilter
    {
        get
        {
            this._rawBodyData.Freeze();
            return this._rawBodyData.GetNullableStruct<JsonElement>("delete_by_filter");
        }
        init
        {
            if (value == null)
            {
                return;
            }

            this._rawBodyData.Set("delete_by_filter", value);
        }
    }

    /// <summary>
    /// If `true`, a `delete_by_filter` that matches more than the maximum number
    /// of documents (see https://turbopuffer.com/docs/limits) deletes up to that
    /// maximum, and sets `rows_remaining` in the response if more documents may
    /// match. Repeat the request to delete the rest. If `false`, such a request fails
    /// and deletes nothing.
    /// </summary>
    public bool? DeleteByFilterAllowPartial
    {
        get
        {
            this._rawBodyData.Freeze();
            return this._rawBodyData.GetNullableStruct<bool>("delete_by_filter_allow_partial");
        }
        init
        {
            if (value == null)
            {
                return;
            }

            this._rawBodyData.Set("delete_by_filter_allow_partial", value);
        }
    }

    /// <summary>
    /// A condition evaluated against the current value of each document targeted
    /// by a delete write. Only documents that pass the condition are deleted.
    /// </summary>
    public JsonElement? DeleteCondition
    {
        get
        {
            this._rawBodyData.Freeze();
            return this._rawBodyData.GetNullableStruct<JsonElement>("delete_condition");
        }
        init
        {
            if (value == null)
            {
                return;
            }

            this._rawBodyData.Set("delete_condition", value);
        }
    }

    /// <summary>
    /// The IDs of documents to delete.
    /// </summary>
    public IReadOnlyList<ID>? Deletes
    {
        get
        {
            this._rawBodyData.Freeze();
            return this._rawBodyData.GetNullableStruct<ImmutableArray<ID>>("deletes");
        }
        init
        {
            if (value == null)
            {
                return;
            }

            this._rawBodyData.Set<ImmutableArray<ID>?>(
                "deletes",
                value == null ? null : ImmutableArray.ToImmutableArray(value)
            );
        }
    }

    /// <summary>
    /// Disables write throttling (HTTP 429 responses) when a namespace's unindexed
    /// data exceeds its limit, such as during initial data loading or bulk updates.
    /// While over the limit, strongly consistent queries fail, so use eventual consistency
    /// instead, which searches only part of the unindexed data.
    /// </summary>
    public bool? DisableBackpressure
    {
        get
        {
            this._rawBodyData.Freeze();
            return this._rawBodyData.GetNullableStruct<bool>("disable_backpressure");
        }
        init
        {
            if (value == null)
            {
                return;
            }

            this._rawBodyData.Set("disable_backpressure", value);
        }
    }

    /// <summary>
    /// A function used to calculate vector similarity.
    /// </summary>
    public ApiEnum<string, DistanceMetric>? DistanceMetric
    {
        get
        {
            this._rawBodyData.Freeze();
            return this._rawBodyData.GetNullableClass<ApiEnum<string, DistanceMetric>>(
                "distance_metric"
            );
        }
        init
        {
            if (value == null)
            {
                return;
            }

            this._rawBodyData.Set("distance_metric", value);
        }
    }

    /// <summary>
    /// The encryption configuration for a namespace.
    /// </summary>
    public Encryption? Encryption
    {
        get
        {
            this._rawBodyData.Freeze();
            return this._rawBodyData.GetNullableClass<Encryption>("encryption");
        }
        init
        {
            if (value == null)
            {
                return;
            }

            this._rawBodyData.Set("encryption", value);
        }
    }

    /// <summary>
    /// Sets the attributes in `patch` on every document that matches `filters`. Applied
    /// after `delete_by_filter` but before any other write operations in the same request.
    /// </summary>
    public PatchByFilter? PatchByFilter
    {
        get
        {
            this._rawBodyData.Freeze();
            return this._rawBodyData.GetNullableClass<PatchByFilter>("patch_by_filter");
        }
        init
        {
            if (value == null)
            {
                return;
            }

            this._rawBodyData.Set("patch_by_filter", value);
        }
    }

    /// <summary>
    /// If `true`, a `patch_by_filter` that matches more than the maximum number of
    /// documents (see https://turbopuffer.com/docs/limits) patches up to that maximum,
    /// and sets `rows_remaining` in the response if more documents may match. Repeat
    /// the request to patch the rest. If `false`, such a request fails and patches nothing.
    /// </summary>
    public bool? PatchByFilterAllowPartial
    {
        get
        {
            this._rawBodyData.Freeze();
            return this._rawBodyData.GetNullableStruct<bool>("patch_by_filter_allow_partial");
        }
        init
        {
            if (value == null)
            {
                return;
            }

            this._rawBodyData.Set("patch_by_filter_allow_partial", value);
        }
    }

    /// <summary>
    /// Documents to patch, in a columnar format. Like `upsert_columns`, but only
    /// the specified attributes are written. Patches to IDs that don't exist are
    /// ignored. Vector attributes and embedding sources can't be patched.
    /// </summary>
    public Columns? PatchColumns
    {
        get
        {
            this._rawBodyData.Freeze();
            return this._rawBodyData.GetNullableClass<Columns>("patch_columns");
        }
        init
        {
            if (value == null)
            {
                return;
            }

            this._rawBodyData.Set("patch_columns", value);
        }
    }

    /// <summary>
    /// A condition evaluated against the current value of each document targeted
    /// by a patch write. Only documents that pass the condition are patched.
    /// </summary>
    public JsonElement? PatchCondition
    {
        get
        {
            this._rawBodyData.Freeze();
            return this._rawBodyData.GetNullableStruct<JsonElement>("patch_condition");
        }
        init
        {
            if (value == null)
            {
                return;
            }

            this._rawBodyData.Set("patch_condition", value);
        }
    }

    /// <summary>
    /// Documents to patch, in a row-based format. Like `upsert_rows`, but only the
    /// specified attributes are written. Patches to IDs that don't exist are ignored.
    /// Vector attributes and embedding sources can't be patched.
    /// </summary>
    public IReadOnlyList<Row>? PatchRows
    {
        get
        {
            this._rawBodyData.Freeze();
            return this._rawBodyData.GetNullableStruct<ImmutableArray<Row>>("patch_rows");
        }
        init
        {
            if (value == null)
            {
                return;
            }

            this._rawBodyData.Set<ImmutableArray<Row>?>(
                "patch_rows",
                value == null ? null : ImmutableArray.ToImmutableArray(value)
            );
        }
    }

    /// <summary>
    /// If true, return the IDs of affected rows (deleted, patched, upserted) in
    /// the response. For filtered and conditional writes, only IDs for writes that
    /// succeeded will be included.
    /// </summary>
    public bool? ReturnAffectedIds
    {
        get
        {
            this._rawBodyData.Freeze();
            return this._rawBodyData.GetNullableStruct<bool>("return_affected_ids");
        }
        init
        {
            if (value == null)
            {
                return;
            }

            this._rawBodyData.Set("return_affected_ids", value);
        }
    }

    /// <summary>
    /// The schema of the attributes attached to the documents.
    /// </summary>
    public IReadOnlyDictionary<string, AttributeSchema>? Schema
    {
        get
        {
            this._rawBodyData.Freeze();
            return this._rawBodyData.GetNullableClass<FrozenDictionary<string, AttributeSchema>>(
                "schema"
            );
        }
        init
        {
            if (value == null)
            {
                return;
            }

            this._rawBodyData.Set<FrozenDictionary<string, AttributeSchema>?>(
                "schema",
                value == null ? null : FrozenDictionary.ToFrozenDictionary(value)
            );
        }
    }

    /// <summary>
    /// Configuration for namespace sharding, which partitions a namespace's documents
    /// across multiple internal shards to scale indexing and query throughput beyond
    /// a single machine. Sharding can only be configured on a namespace's inaugural
    /// write, and cannot be added to or changed on an existing namespace.
    /// </summary>
    public ShardingConfig? Sharding
    {
        get
        {
            this._rawBodyData.Freeze();
            return this._rawBodyData.GetNullableClass<ShardingConfig>("sharding");
        }
        init
        {
            if (value == null)
            {
                return;
            }

            this._rawBodyData.Set("sharding", value);
        }
    }

    /// <summary>
    /// Documents to upsert, in a columnar format. Existing documents with matching
    /// IDs are overwritten entirely. Use `patch_columns` to update only specific attributes.
    /// </summary>
    public Columns? UpsertColumns
    {
        get
        {
            this._rawBodyData.Freeze();
            return this._rawBodyData.GetNullableClass<Columns>("upsert_columns");
        }
        init
        {
            if (value == null)
            {
                return;
            }

            this._rawBodyData.Set("upsert_columns", value);
        }
    }

    /// <summary>
    /// A condition evaluated against the current value of each document targeted
    /// by an upsert write. Only documents that pass the condition are upserted.
    /// </summary>
    public JsonElement? UpsertCondition
    {
        get
        {
            this._rawBodyData.Freeze();
            return this._rawBodyData.GetNullableStruct<JsonElement>("upsert_condition");
        }
        init
        {
            if (value == null)
            {
                return;
            }

            this._rawBodyData.Set("upsert_condition", value);
        }
    }

    /// <summary>
    /// Documents to upsert, in a row-based format. Each row has an `id` and any
    /// number of other attributes. Existing documents with matching IDs are overwritten
    /// entirely. Use `patch_rows` to update only specific attributes. If the namespace
    /// has vector attributes, every document must include all of them.
    /// </summary>
    public IReadOnlyList<Row>? UpsertRows
    {
        get
        {
            this._rawBodyData.Freeze();
            return this._rawBodyData.GetNullableStruct<ImmutableArray<Row>>("upsert_rows");
        }
        init
        {
            if (value == null)
            {
                return;
            }

            this._rawBodyData.Set<ImmutableArray<Row>?>(
                "upsert_rows",
                value == null ? null : ImmutableArray.ToImmutableArray(value)
            );
        }
    }

    public NamespaceWriteParams() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public NamespaceWriteParams(NamespaceWriteParams namespaceWriteParams)
        : base(namespaceWriteParams)
    {
        this.Namespace = namespaceWriteParams.Namespace;

        this._rawBodyData = new(namespaceWriteParams._rawBodyData);
    }
#pragma warning restore CS8618

    public NamespaceWriteParams(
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
    NamespaceWriteParams(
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
    public static NamespaceWriteParams FromRawUnchecked(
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

    public virtual bool Equals(NamespaceWriteParams? other)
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
        return new UriBuilder(
            options.BaseUrl.ToString().TrimEnd('/')
                + string.Format("/v2/namespaces/{0}", this.Namespace)
        )
        {
            Query = this.QueryString(options),
        }.Uri;
    }

    internal override string RelativeUrl(ClientOptions options) =>
        string.Format("/v2/namespaces/{0}", this.Namespace);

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
/// Sets the attributes in `patch` on every document that matches `filters`. Applied
/// after `delete_by_filter` but before any other write operations in the same request.
/// </summary>
[JsonConverter(typeof(JsonModelConverter<PatchByFilter, PatchByFilterFromRaw>))]
public sealed record class PatchByFilter : JsonModel
{
    /// <summary>
    /// Filter by attributes. Same syntax as the query endpoint.
    /// </summary>
    public required JsonElement Filters
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotAbsentElement("filters");
        }
        init { this._rawData.Set("filters", value); }
    }

    /// <summary>
    /// The attributes to set on each matching document, mapped to their new values.
    /// Vector attributes and embedding sources can't be patched.
    /// </summary>
    public required IReadOnlyDictionary<string, JsonElement> Patch
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<FrozenDictionary<string, JsonElement>>("patch");
        }
        init
        {
            this._rawData.Set<FrozenDictionary<string, JsonElement>>(
                "patch",
                FrozenDictionary.ToFrozenDictionary(value)
            );
        }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        _ = this.Filters;
        _ = this.Patch;
    }

    public PatchByFilter() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public PatchByFilter(PatchByFilter patchByFilter)
        : base(patchByFilter) { }
#pragma warning restore CS8618

    public PatchByFilter(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    PatchByFilter(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="PatchByFilterFromRaw.FromRawUnchecked"/>
    public static PatchByFilter FromRawUnchecked(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class PatchByFilterFromRaw : IFromRawJson<PatchByFilter>
{
    /// <inheritdoc/>
    public PatchByFilter FromRawUnchecked(IReadOnlyDictionary<string, JsonElement> rawData) =>
        PatchByFilter.FromRawUnchecked(rawData);
}
