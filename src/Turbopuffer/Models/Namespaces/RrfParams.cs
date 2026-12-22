using System.Collections.Frozen;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Turbopuffer.Core;

namespace Turbopuffer.Models.Namespaces;

/// <summary>
/// Configuration options for reciprocal rank fusion (RRF).
/// </summary>
[JsonConverter(typeof(JsonModelConverter<RrfParams, RrfParamsFromRaw>))]
public sealed record class RrfParams : JsonModel
{
    /// <summary>
    /// Attributes to deduplicate and fuse rows by instead of document `id`. Every
    /// subquery must return these attributes (via `include_attributes` or `exclude_attributes`).
    /// Each subquery contributes at most once per key, keeping the row with the
    /// highest single-subquery RRF contribution (breaking ties by earlier subquery).
    /// Rows with a `null` value for any `dedupe_by` attribute fall back to deduplicating
    /// by their own `id`.
    /// </summary>
    public IReadOnlyList<string>? DedupeBy
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<ImmutableArray<string>>("dedupe_by");
        }
        init
        {
            if (value == null)
            {
                return;
            }

            this._rawData.Set<ImmutableArray<string>?>(
                "dedupe_by",
                value == null ? null : ImmutableArray.ToImmutableArray(value)
            );
        }
    }

    /// <summary>
    /// RRF rank constant (`k`). Must be greater than zero. Defaults to `60`.
    /// </summary>
    public long? RankConstant
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<long>("rank_constant");
        }
        init
        {
            if (value == null)
            {
                return;
            }

            this._rawData.Set("rank_constant", value);
        }
    }

    /// <summary>
    /// A positive weight for each subquery, in the same order as `queries`. The number
    /// of weights must match the number of subqueries. When omitted, every subquery
    /// has a weight of `1`.
    /// </summary>
    public IReadOnlyList<float>? Weights
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<ImmutableArray<float>>("weights");
        }
        init
        {
            if (value == null)
            {
                return;
            }

            this._rawData.Set<ImmutableArray<float>?>(
                "weights",
                value == null ? null : ImmutableArray.ToImmutableArray(value)
            );
        }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        _ = this.DedupeBy;
        _ = this.RankConstant;
        _ = this.Weights;
    }

    public RrfParams() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public RrfParams(RrfParams rrfParams)
        : base(rrfParams) { }
#pragma warning restore CS8618

    public RrfParams(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    RrfParams(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="RrfParamsFromRaw.FromRawUnchecked"/>
    public static RrfParams FromRawUnchecked(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class RrfParamsFromRaw : IFromRawJson<RrfParams>
{
    /// <inheritdoc/>
    public RrfParams FromRawUnchecked(IReadOnlyDictionary<string, JsonElement> rawData) =>
        RrfParams.FromRawUnchecked(rawData);
}
