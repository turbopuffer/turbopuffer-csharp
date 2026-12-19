using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Turbopuffer.Core;
using Turbopuffer.Models.Namespaces;

namespace Turbopuffer.Services;

/// <summary>
/// NOTE: Do not inherit from this type outside the SDK unless you're okay with breaking
/// changes in non-major versions. We may add new methods in the future that cause
/// existing derived classes to break.
/// </summary>
public interface INamespaceService
{
    /// <summary>
    /// Returns a view of this service that provides access to raw HTTP responses
    /// for each method.
    /// </summary>
    INamespaceServiceWithRawResponse WithRawResponse { get; }

    /// <summary>
    /// Returns a view of this service with the given option modifications applied.
    ///
    /// <para>The original service is not modified.</para>
    /// </summary>
    INamespaceService WithOptions(Func<ClientOptions, ClientOptions> modifier);

    /// <summary>
    /// Create an instant, copy-on-write clone of a namespace. See
    /// https://turbopuffer.com/docs/branching.
    /// </summary>
    Task<NamespaceBranchFromResponse> BranchFrom(
        NamespaceBranchFromParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Request cancellation of an asynchronous copy. Only `copy_from_namespace`
    /// supports cancellation currently. Requires write access to the destination
    /// namespace. Poll with the same token to check the outcome. A cancelled copy has
    /// `result.error.status_code` set to 410. The copy can still succeed if it finishes
    /// before cancellation takes effect. Cancellation does not undo committed writes or
    /// their charges.
    /// </summary>
    Task<OperationCancellation> CancelCopyFrom(
        NamespaceCancelCopyFromParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <inheritdoc cref="CancelCopyFrom(NamespaceCancelCopyFromParams, CancellationToken)"/>
    Task<OperationCancellation> CancelCopyFrom(
        string token,
        NamespaceCancelCopyFromParams? parameters = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Request cancellation of an asynchronous operation. Requires write access to the
    /// namespace. Currently, only `copy_from_namespace` supports cancellation. Other
    /// operation types return HTTP 400. The operation can finish before cancellation
    /// takes effect. Poll with the same token until `status` is `finished`. If the
    /// operation was cancelled, `result.error.status_code` is 410. Cancellation does
    /// not undo committed writes or their charges. See
    /// https://turbopuffer.com/docs/api-overview#cancelling-an-operation.
    /// </summary>
    Task<OperationCancellation> CancelOperation(
        NamespaceCancelOperationParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <inheritdoc cref="CancelOperation(NamespaceCancelOperationParams, CancellationToken)"/>
    Task<OperationCancellation> CancelOperation(
        string token,
        NamespaceCancelOperationParams? parameters = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Copy all documents from another namespace into this one. See
    /// https://turbopuffer.com/docs/write#param-copy_from_namespace.
    /// </summary>
    Task<NamespaceCopyFromResponse> CopyFrom(
        NamespaceCopyFromParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Delete a namespace and all of its documents. This can't be undone. See
    /// https://turbopuffer.com/docs/delete-namespace.
    /// </summary>
    Task<NamespaceDeleteAllResponse> DeleteAll(
        NamespaceDeleteAllParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Explain a query plan.
    /// </summary>
    Task<NamespaceExplainQueryResponse> ExplainQuery(
        NamespaceExplainQueryParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Signal turbopuffer to prepare for low-latency requests. See
    /// https://turbopuffer.com/docs/warm-cache.
    /// </summary>
    Task<NamespaceHintCacheWarmResponse> HintCacheWarm(
        NamespaceHintCacheWarmParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Get metadata about a namespace. See https://turbopuffer.com/docs/metadata.
    /// </summary>
    Task<NamespaceMetadata> Metadata(
        NamespaceMetadataParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Run multiple queries against a namespace concurrently, such as for a hybrid
    /// search. Returns each query's results separately, or a single combined list when
    /// `rerank_by` is set. See https://turbopuffer.com/docs/query#multi-queries.
    /// </summary>
    Task<NamespaceMultiQueryResponse> MultiQuery(
        NamespaceMultiQueryParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Retrieve the current status of a copy operation. See
    /// https://turbopuffer.com/docs/api-overview#asynchronous-requests.
    /// </summary>
    Task<CopyFromNamespaceOperation> PollCopyFrom(
        NamespacePollCopyFromParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <inheritdoc cref="PollCopyFrom(NamespacePollCopyFromParams, CancellationToken)"/>
    Task<CopyFromNamespaceOperation> PollCopyFrom(
        string token,
        NamespacePollCopyFromParams? parameters = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Query, filter, full-text search and vector search documents. See
    /// https://turbopuffer.com/docs/query.
    /// </summary>
    Task<NamespaceQueryResponse> Query(
        NamespaceQueryParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Evaluate recall. Runs a sample of approximate nearest neighbor (ANN) searches
    /// alongside exhaustive searches for the same query vectors, and reports how many
    /// of the true nearest neighbors the ANN searches found. See
    /// https://turbopuffer.com/docs/recall.
    /// </summary>
    Task<NamespaceRecallResponse> Recall(
        NamespaceRecallParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Get namespace schema. See https://turbopuffer.com/docs/schema.
    /// </summary>
    Task<Dictionary<string, AttributeSchemaConfig>> Schema(
        NamespaceSchemaParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Start copying all documents from another namespace into this one. Returns an
    /// operation token without waiting for the copy to finish. Use the token to poll
    /// for progress and the result or to request cancellation. See
    /// https://turbopuffer.com/docs/api-overview#asynchronous-requests.
    /// </summary>
    Task<NamespaceStartCopyFromResponse> StartCopyFrom(
        NamespaceStartCopyFromParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Update metadata configuration for a namespace. See
    /// https://turbopuffer.com/docs/metadata#change-metadata.
    /// </summary>
    Task<NamespaceMetadata> UpdateMetadata(
        NamespaceUpdateMetadataParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Update namespace schema. See
    /// https://turbopuffer.com/docs/schema#change-the-schema.
    /// </summary>
    Task<Dictionary<string, AttributeSchemaConfig>> UpdateSchema(
        NamespaceUpdateSchemaParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Create, update, or delete documents. See https://turbopuffer.com/docs/write.
    /// </summary>
    Task<NamespaceWriteResponse> Write(
        NamespaceWriteParams parameters,
        CancellationToken cancellationToken = default
    );
}

/// <summary>
/// A view of <see cref="INamespaceService"/> that provides access to raw
/// HTTP responses for each method.
/// </summary>
public interface INamespaceServiceWithRawResponse
{
    /// <summary>
    /// Returns a view of this service with the given option modifications applied.
    ///
    /// <para>The original service is not modified.</para>
    /// </summary>
    INamespaceServiceWithRawResponse WithOptions(Func<ClientOptions, ClientOptions> modifier);

    /// <summary>
    /// Returns a raw HTTP response for <c>post /v2/namespaces/{namespace}?stainless_overload=branchFrom</c>, but is otherwise the
    /// same as <see cref="INamespaceService.BranchFrom(NamespaceBranchFromParams, CancellationToken)"/>.
    /// </summary>
    Task<HttpResponse<NamespaceBranchFromResponse>> BranchFrom(
        NamespaceBranchFromParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Returns a raw HTTP response for <c>delete /v1/namespaces/{namespace}/operations/{token}?stainless_overload=cancelCopyFrom</c>, but is otherwise the
    /// same as <see cref="INamespaceService.CancelCopyFrom(NamespaceCancelCopyFromParams, CancellationToken)"/>.
    /// </summary>
    Task<HttpResponse<OperationCancellation>> CancelCopyFrom(
        NamespaceCancelCopyFromParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <inheritdoc cref="CancelCopyFrom(NamespaceCancelCopyFromParams, CancellationToken)"/>
    Task<HttpResponse<OperationCancellation>> CancelCopyFrom(
        string token,
        NamespaceCancelCopyFromParams? parameters = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Returns a raw HTTP response for <c>delete /v1/namespaces/{namespace}/operations/{token}</c>, but is otherwise the
    /// same as <see cref="INamespaceService.CancelOperation(NamespaceCancelOperationParams, CancellationToken)"/>.
    /// </summary>
    Task<HttpResponse<OperationCancellation>> CancelOperation(
        NamespaceCancelOperationParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <inheritdoc cref="CancelOperation(NamespaceCancelOperationParams, CancellationToken)"/>
    Task<HttpResponse<OperationCancellation>> CancelOperation(
        string token,
        NamespaceCancelOperationParams? parameters = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Returns a raw HTTP response for <c>post /v2/namespaces/{namespace}?stainless_overload=copyFrom</c>, but is otherwise the
    /// same as <see cref="INamespaceService.CopyFrom(NamespaceCopyFromParams, CancellationToken)"/>.
    /// </summary>
    Task<HttpResponse<NamespaceCopyFromResponse>> CopyFrom(
        NamespaceCopyFromParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Returns a raw HTTP response for <c>delete /v2/namespaces/{namespace}</c>, but is otherwise the
    /// same as <see cref="INamespaceService.DeleteAll(NamespaceDeleteAllParams, CancellationToken)"/>.
    /// </summary>
    Task<HttpResponse<NamespaceDeleteAllResponse>> DeleteAll(
        NamespaceDeleteAllParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Returns a raw HTTP response for <c>post /v2/namespaces/{namespace}/explain_query</c>, but is otherwise the
    /// same as <see cref="INamespaceService.ExplainQuery(NamespaceExplainQueryParams, CancellationToken)"/>.
    /// </summary>
    Task<HttpResponse<NamespaceExplainQueryResponse>> ExplainQuery(
        NamespaceExplainQueryParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Returns a raw HTTP response for <c>get /v1/namespaces/{namespace}/hint_cache_warm</c>, but is otherwise the
    /// same as <see cref="INamespaceService.HintCacheWarm(NamespaceHintCacheWarmParams, CancellationToken)"/>.
    /// </summary>
    Task<HttpResponse<NamespaceHintCacheWarmResponse>> HintCacheWarm(
        NamespaceHintCacheWarmParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Returns a raw HTTP response for <c>get /v2/namespaces/{namespace}/metadata</c>, but is otherwise the
    /// same as <see cref="INamespaceService.Metadata(NamespaceMetadataParams, CancellationToken)"/>.
    /// </summary>
    Task<HttpResponse<NamespaceMetadata>> Metadata(
        NamespaceMetadataParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Returns a raw HTTP response for <c>post /v2/namespaces/{namespace}/query?stainless_overload=multiQuery</c>, but is otherwise the
    /// same as <see cref="INamespaceService.MultiQuery(NamespaceMultiQueryParams, CancellationToken)"/>.
    /// </summary>
    Task<HttpResponse<NamespaceMultiQueryResponse>> MultiQuery(
        NamespaceMultiQueryParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Returns a raw HTTP response for <c>get /v1/namespaces/{namespace}/operations/{token}?stainless_overload=pollCopyFrom</c>, but is otherwise the
    /// same as <see cref="INamespaceService.PollCopyFrom(NamespacePollCopyFromParams, CancellationToken)"/>.
    /// </summary>
    Task<HttpResponse<CopyFromNamespaceOperation>> PollCopyFrom(
        NamespacePollCopyFromParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <inheritdoc cref="PollCopyFrom(NamespacePollCopyFromParams, CancellationToken)"/>
    Task<HttpResponse<CopyFromNamespaceOperation>> PollCopyFrom(
        string token,
        NamespacePollCopyFromParams? parameters = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Returns a raw HTTP response for <c>post /v2/namespaces/{namespace}/query</c>, but is otherwise the
    /// same as <see cref="INamespaceService.Query(NamespaceQueryParams, CancellationToken)"/>.
    /// </summary>
    Task<HttpResponse<NamespaceQueryResponse>> Query(
        NamespaceQueryParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Returns a raw HTTP response for <c>post /v1/namespaces/{namespace}/_debug/recall</c>, but is otherwise the
    /// same as <see cref="INamespaceService.Recall(NamespaceRecallParams, CancellationToken)"/>.
    /// </summary>
    Task<HttpResponse<NamespaceRecallResponse>> Recall(
        NamespaceRecallParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Returns a raw HTTP response for <c>get /v1/namespaces/{namespace}/schema</c>, but is otherwise the
    /// same as <see cref="INamespaceService.Schema(NamespaceSchemaParams, CancellationToken)"/>.
    /// </summary>
    Task<HttpResponse<Dictionary<string, AttributeSchemaConfig>>> Schema(
        NamespaceSchemaParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Returns a raw HTTP response for <c>post /v2/namespaces/{namespace}/async?stainless_overload=startCopyFrom</c>, but is otherwise the
    /// same as <see cref="INamespaceService.StartCopyFrom(NamespaceStartCopyFromParams, CancellationToken)"/>.
    /// </summary>
    Task<HttpResponse<NamespaceStartCopyFromResponse>> StartCopyFrom(
        NamespaceStartCopyFromParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Returns a raw HTTP response for <c>patch /v1/namespaces/{namespace}/metadata</c>, but is otherwise the
    /// same as <see cref="INamespaceService.UpdateMetadata(NamespaceUpdateMetadataParams, CancellationToken)"/>.
    /// </summary>
    Task<HttpResponse<NamespaceMetadata>> UpdateMetadata(
        NamespaceUpdateMetadataParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Returns a raw HTTP response for <c>post /v1/namespaces/{namespace}/schema</c>, but is otherwise the
    /// same as <see cref="INamespaceService.UpdateSchema(NamespaceUpdateSchemaParams, CancellationToken)"/>.
    /// </summary>
    Task<HttpResponse<Dictionary<string, AttributeSchemaConfig>>> UpdateSchema(
        NamespaceUpdateSchemaParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Returns a raw HTTP response for <c>post /v2/namespaces/{namespace}</c>, but is otherwise the
    /// same as <see cref="INamespaceService.Write(NamespaceWriteParams, CancellationToken)"/>.
    /// </summary>
    Task<HttpResponse<NamespaceWriteResponse>> Write(
        NamespaceWriteParams parameters,
        CancellationToken cancellationToken = default
    );
}
