using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using Turbopuffer.Core;
using Turbopuffer.Exceptions;
using Turbopuffer.Services;

namespace Turbopuffer.Models.Namespaces;

/// <summary>
/// A single page from the paginated endpoint that <see cref="INamespaceService.ListOperations(NamespaceListOperationsParams, CancellationToken)"/> queries.
/// </summary>
public sealed class NamespaceListOperationsPage(
    INamespaceServiceWithRawResponse service,
    NamespaceListOperationsParams parameters,
    NamespaceListOperationsPageResponse response
) : IPage<OperationSummary>
{
    /// <inheritdoc/>
    public IReadOnlyList<OperationSummary> Items
    {
        get { return response.Operations; }
    }

    /// <inheritdoc/>
    public bool HasNext()
    {
        try
        {
            return this.Items.Count > 0 && response.NextCursor != null;
        }
        catch (TurbopufferInvalidDataException)
        {
            // If accessing the response data to determine if there's a next page failed, then just
            // assume there's no next page.
            return false;
        }
    }

    /// <inheritdoc/>
    async Task<IPage<OperationSummary>> IPage<OperationSummary>.Next(
        CancellationToken cancellationToken
    ) => await this.Next(cancellationToken).ConfigureAwait(false);

    /// <inheritdoc cref="IPage{T}.Next"/>
    public async Task<NamespaceListOperationsPage> Next(
        CancellationToken cancellationToken = default
    )
    {
        var nextCursor =
            response.NextCursor ?? throw new InvalidOperationException("Cannot request next page");
        using var nextResponse = await service
            .ListOperations(parameters with { Cursor = nextCursor }, cancellationToken)
            .ConfigureAwait(false);
        return await nextResponse.Deserialize(cancellationToken).ConfigureAwait(false);
    }

    /// <inheritdoc/>
    public void Validate()
    {
        response.Validate();
    }

    public override string ToString() =>
        JsonSerializer.Serialize(
            FriendlyJsonPrinter.PrintValue(JsonSerializer.SerializeToElement(this.Items)),
            ModelBase.ToStringSerializerOptions
        );

    public override bool Equals(object? obj)
    {
        if (obj is not NamespaceListOperationsPage other)
        {
            return false;
        }

        return Enumerable.SequenceEqual(this.Items, other.Items);
    }

    public override int GetHashCode() => 0;
}
