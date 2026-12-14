using System.Collections.Frozen;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Text.Json;
using System.Text.Json.Serialization;
using Turbopuffer.Core;

namespace Turbopuffer.Models.Namespaces;

/// <summary>
/// The result of a multi-query.
/// </summary>
[JsonConverter(
    typeof(JsonModelConverter<NamespaceMultiQueryResponse, NamespaceMultiQueryResponseFromRaw>)
)]
public sealed record class NamespaceMultiQueryResponse : JsonModel
{
    /// <summary>
    /// The billing information for a query.
    /// </summary>
    public required QueryBilling Billing
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<QueryBilling>("billing");
        }
        init { this._rawData.Set("billing", value); }
    }

    /// <summary>
    /// The performance information for a query.
    /// </summary>
    public required QueryPerformance Performance
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<QueryPerformance>("performance");
        }
        init { this._rawData.Set("performance", value); }
    }

    /// <summary>
    /// The results of each subquery, in the same order as `queries`. With `rerank_by`,
    /// a single result combining the subqueries' rows.
    /// </summary>
    public required IReadOnlyList<Result> Results
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<ImmutableArray<Result>>("results");
        }
        init
        {
            this._rawData.Set<ImmutableArray<Result>>(
                "results",
                ImmutableArray.ToImmutableArray(value)
            );
        }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        this.Billing.Validate();
        this.Performance.Validate();
        foreach (var item in this.Results)
        {
            item.Validate();
        }
    }

    public NamespaceMultiQueryResponse() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public NamespaceMultiQueryResponse(NamespaceMultiQueryResponse namespaceMultiQueryResponse)
        : base(namespaceMultiQueryResponse) { }
#pragma warning restore CS8618

    public NamespaceMultiQueryResponse(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    NamespaceMultiQueryResponse(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="NamespaceMultiQueryResponseFromRaw.FromRawUnchecked"/>
    public static NamespaceMultiQueryResponse FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class NamespaceMultiQueryResponseFromRaw : IFromRawJson<NamespaceMultiQueryResponse>
{
    /// <inheritdoc/>
    public NamespaceMultiQueryResponse FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => NamespaceMultiQueryResponse.FromRawUnchecked(rawData);
}

/// <summary>
/// The result of a query, or of one subquery of a multi-query. With `aggregate_by`,
/// `aggregations` maps each aggregation's label to its value. With `group_by` as
/// well, `aggregation_groups` holds one object per group instead, with its group
/// key and the value of each aggregation.
/// </summary>
[JsonConverter(typeof(JsonModelConverter<Result, ResultFromRaw>))]
public sealed record class Result : JsonModel
{
    /// <summary>
    /// One object per group, sorted by group key. Only present when both `aggregate_by`
    /// and `group_by` are set.
    /// </summary>
    public IReadOnlyList<IReadOnlyDictionary<string, JsonElement>>? AggregationGroups
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<
                ImmutableArray<FrozenDictionary<string, JsonElement>>
            >("aggregation_groups");
        }
        init
        {
            if (value == null)
            {
                return;
            }

            this._rawData.Set<ImmutableArray<FrozenDictionary<string, JsonElement>>?>(
                "aggregation_groups",
                value == null
                    ? null
                    : ImmutableArray.ToImmutableArray(
                        Enumerable.Select(
                            value,
                            (item) => FrozenDictionary.ToFrozenDictionary(item)
                        )
                    )
            );
        }
    }

    /// <summary>
    /// Maps the label of each aggregation in `aggregate_by` to its computed value.
    /// Only present when `aggregate_by` is set without `group_by`.
    /// </summary>
    public IReadOnlyDictionary<string, JsonElement>? Aggregations
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<FrozenDictionary<string, JsonElement>>(
                "aggregations"
            );
        }
        init
        {
            if (value == null)
            {
                return;
            }

            this._rawData.Set<FrozenDictionary<string, JsonElement>?>(
                "aggregations",
                value == null ? null : FrozenDictionary.ToFrozenDictionary(value)
            );
        }
    }

    /// <summary>
    /// The documents that matched the query, ordered by `rank_by`. Only present when
    /// `rank_by` is set.
    /// </summary>
    public IReadOnlyList<Row>? Rows
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<ImmutableArray<Row>>("rows");
        }
        init
        {
            if (value == null)
            {
                return;
            }

            this._rawData.Set<ImmutableArray<Row>?>(
                "rows",
                value == null ? null : ImmutableArray.ToImmutableArray(value)
            );
        }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        _ = this.AggregationGroups;
        _ = this.Aggregations;
        foreach (var item in this.Rows ?? [])
        {
            item.Validate();
        }
    }

    public Result() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public Result(Result result)
        : base(result) { }
#pragma warning restore CS8618

    public Result(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    Result(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="ResultFromRaw.FromRawUnchecked"/>
    public static Result FromRawUnchecked(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class ResultFromRaw : IFromRawJson<Result>
{
    /// <inheritdoc/>
    public Result FromRawUnchecked(IReadOnlyDictionary<string, JsonElement> rawData) =>
        Result.FromRawUnchecked(rawData);
}
