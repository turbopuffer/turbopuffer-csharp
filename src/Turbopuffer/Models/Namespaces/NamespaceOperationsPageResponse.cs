using System.Collections.Frozen;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Turbopuffer.Core;

namespace Turbopuffer.Models.Namespaces;

[JsonConverter(
    typeof(JsonModelConverter<
        NamespaceOperationsPageResponse,
        NamespaceOperationsPageResponseFromRaw
    >)
)]
public sealed record class NamespaceOperationsPageResponse : JsonModel
{
    /// <summary>
    /// The cursor for the next page, or null on the last page.
    /// </summary>
    public required string? NextCursor
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("next_cursor");
        }
        init { this._rawData.Set("next_cursor", value); }
    }

    /// <summary>
    /// The operations on this page, in ascending order of start time.
    /// </summary>
    public required IReadOnlyList<OperationSummary> Operations
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<ImmutableArray<OperationSummary>>("operations");
        }
        init
        {
            this._rawData.Set<ImmutableArray<OperationSummary>>(
                "operations",
                ImmutableArray.ToImmutableArray(value)
            );
        }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        _ = this.NextCursor;
        foreach (var item in this.Operations)
        {
            item.Validate();
        }
    }

    public NamespaceOperationsPageResponse() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public NamespaceOperationsPageResponse(
        NamespaceOperationsPageResponse namespaceOperationsPageResponse
    )
        : base(namespaceOperationsPageResponse) { }
#pragma warning restore CS8618

    public NamespaceOperationsPageResponse(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    NamespaceOperationsPageResponse(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="NamespaceOperationsPageResponseFromRaw.FromRawUnchecked"/>
    public static NamespaceOperationsPageResponse FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class NamespaceOperationsPageResponseFromRaw : IFromRawJson<NamespaceOperationsPageResponse>
{
    /// <inheritdoc/>
    public NamespaceOperationsPageResponse FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => NamespaceOperationsPageResponse.FromRawUnchecked(rawData);
}
