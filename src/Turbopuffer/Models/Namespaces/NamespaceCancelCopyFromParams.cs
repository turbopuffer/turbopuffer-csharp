using System;
using System.Collections.Frozen;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Net.Http;
using System.Text.Json;
using Turbopuffer.Core;

namespace Turbopuffer.Models.Namespaces;

/// <summary>
/// Request cancellation of an asynchronous copy. Only `copy_from_namespace` supports
/// cancellation currently. Requires write access to the destination namespace. Poll
/// with the same token to check the outcome. A cancelled copy has `result.error.status_code`
/// set to 410. The copy can still succeed if it finishes before cancellation takes
/// effect. Cancellation does not undo committed writes or their charges.
///
/// <para>NOTE: Do not inherit from this type outside the SDK unless you're okay with
/// breaking changes in non-major versions. We may add new methods in the future that
/// cause existing derived classes to break.</para>
/// </summary>
public record class NamespaceCancelCopyFromParams : ParamsBase
{
    public string? Namespace { get; init; }

    public string? Token { get; init; }

    public NamespaceCancelCopyFromParams() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public NamespaceCancelCopyFromParams(
        NamespaceCancelCopyFromParams namespaceCancelCopyFromParams
    )
        : base(namespaceCancelCopyFromParams)
    {
        this.Namespace = namespaceCancelCopyFromParams.Namespace;
        this.Token = namespaceCancelCopyFromParams.Token;
    }
#pragma warning restore CS8618

    public NamespaceCancelCopyFromParams(
        IReadOnlyDictionary<string, JsonElement> rawHeaderData,
        IReadOnlyDictionary<string, JsonElement> rawQueryData
    )
    {
        this._rawHeaderData = new(rawHeaderData);
        this._rawQueryData = new(rawQueryData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    NamespaceCancelCopyFromParams(
        FrozenDictionary<string, JsonElement> rawHeaderData,
        FrozenDictionary<string, JsonElement> rawQueryData,
        string namespace_,
        string token
    )
    {
        this._rawHeaderData = new(rawHeaderData);
        this._rawQueryData = new(rawQueryData);
        this.Namespace = namespace_;
        this.Token = token;
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="IFromRawJson{T}.FromRawUnchecked"/>
    public static NamespaceCancelCopyFromParams FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawHeaderData,
        IReadOnlyDictionary<string, JsonElement> rawQueryData,
        string namespace_,
        string token
    )
    {
        return new(
            FrozenDictionary.ToFrozenDictionary(rawHeaderData),
            FrozenDictionary.ToFrozenDictionary(rawQueryData),
            namespace_,
            token
        );
    }

    public override string ToString() =>
        JsonSerializer.Serialize(
            FriendlyJsonPrinter.PrintValue(
                new Dictionary<string, JsonElement>()
                {
                    ["Namespace"] = JsonSerializer.SerializeToElement(this.Namespace),
                    ["Token"] = JsonSerializer.SerializeToElement(this.Token),
                    ["HeaderData"] = FriendlyJsonPrinter.PrintValue(
                        JsonSerializer.SerializeToElement(this._rawHeaderData.Freeze())
                    ),
                    ["QueryData"] = FriendlyJsonPrinter.PrintValue(
                        JsonSerializer.SerializeToElement(this._rawQueryData.Freeze())
                    ),
                }
            ),
            ModelBase.ToStringSerializerOptions
        );

    public virtual bool Equals(NamespaceCancelCopyFromParams? other)
    {
        if (other == null)
        {
            return false;
        }
        return (this.Namespace?.Equals(other.Namespace) ?? other.Namespace == null)
            && (this.Token?.Equals(other.Token) ?? other.Token == null)
            && this._rawHeaderData.Equals(other._rawHeaderData)
            && this._rawQueryData.Equals(other._rawQueryData);
    }

    public override Uri Url(ClientOptions options)
    {
        var queryString = this.QueryString(options);
        return new UriBuilder(
            options.BaseUrl.ToString().TrimEnd('/')
                + string.Format("/v1/namespaces/{0}/operations/{1}", this.Namespace, this.Token)
        )
        {
            Query = string.IsNullOrEmpty(queryString)
                ? "stainless_overload=cancelCopyFrom"
                : ("stainless_overload=cancelCopyFrom&" + queryString),
        }.Uri;
    }

    internal override string RelativeUrl(ClientOptions options) =>
        string.Format("/v1/namespaces/{0}/operations/{1}", this.Namespace, this.Token)
        + "?stainless_overload=cancelCopyFrom";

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
