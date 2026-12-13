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
        NamespaceListOperationsPageResponse,
        NamespaceListOperationsPageResponseFromRaw
    >)
)]
public sealed record class NamespaceListOperationsPageResponse : JsonModel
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

    public NamespaceListOperationsPageResponse() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public NamespaceListOperationsPageResponse(
        NamespaceListOperationsPageResponse namespaceListOperationsPageResponse
    )
        : base(namespaceListOperationsPageResponse) { }
#pragma warning restore CS8618

    public NamespaceListOperationsPageResponse(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    NamespaceListOperationsPageResponse(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="NamespaceListOperationsPageResponseFromRaw.FromRawUnchecked"/>
    public static NamespaceListOperationsPageResponse FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class NamespaceListOperationsPageResponseFromRaw : IFromRawJson<NamespaceListOperationsPageResponse>
{
    /// <inheritdoc/>
    public NamespaceListOperationsPageResponse FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => NamespaceListOperationsPageResponse.FromRawUnchecked(rawData);
}
