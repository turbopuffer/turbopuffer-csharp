using System;
using System.Collections.Frozen;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text.Json;
using Turbopuffer.Core;

namespace Turbopuffer.Models.Namespaces;

/// <summary>
/// Start copying all documents from another namespace into this one. Returns an
/// operation token without waiting for the copy to finish. Use the token to poll
/// for progress and the result or to request cancellation. See https://turbopuffer.com/docs/api-overview#asynchronous-requests.
///
/// <para>NOTE: Do not inherit from this type outside the SDK unless you're okay with
/// breaking changes in non-major versions. We may add new methods in the future that
/// cause existing derived classes to break.</para>
/// </summary>
public record class NamespaceStartCopyFromParams : ParamsBase
{
    readonly JsonDictionary _rawBodyData = new();
    public IReadOnlyDictionary<string, JsonElement> RawBodyData
    {
        get { return this._rawBodyData.Freeze(); }
    }

    public string? Namespace { get; init; }

    /// <summary>
    /// The namespace to copy documents from.
    /// </summary>
    public required string SourceNamespace
    {
        get
        {
            this._rawBodyData.Freeze();
            return this._rawBodyData.GetNotNullClass<string>("source_namespace");
        }
        init { this._rawBodyData.Set("source_namespace", value); }
    }

    /// <summary>
    /// (Optional) The encryption configuration for the destination namespace.
    /// </summary>
    public Encryption? DestEncryption
    {
        get
        {
            this._rawBodyData.Freeze();
            return this._rawBodyData.GetNullableClass<Encryption>("dest_encryption");
        }
        init
        {
            if (value == null)
            {
                return;
            }

            this._rawBodyData.Set("dest_encryption", value);
        }
    }

    /// <summary>
    /// (Optional) An API key for the organization containing the source namespace.
    /// Omit to copy from the same organization.
    /// </summary>
    public string? SourceApiKey
    {
        get
        {
            this._rawBodyData.Freeze();
            return this._rawBodyData.GetNullableClass<string>("source_api_key");
        }
        init
        {
            if (value == null)
            {
                return;
            }

            this._rawBodyData.Set("source_api_key", value);
        }
    }

    /// <summary>
    /// (Optional) The region of the source namespace, e.g. `aws-us-east-1`. Omit
    /// to copy from the same region.
    /// </summary>
    public string? SourceRegion
    {
        get
        {
            this._rawBodyData.Freeze();
            return this._rawBodyData.GetNullableClass<string>("source_region");
        }
        init
        {
            if (value == null)
            {
                return;
            }

            this._rawBodyData.Set("source_region", value);
        }
    }

    public NamespaceStartCopyFromParams() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public NamespaceStartCopyFromParams(NamespaceStartCopyFromParams namespaceStartCopyFromParams)
        : base(namespaceStartCopyFromParams)
    {
        this.Namespace = namespaceStartCopyFromParams.Namespace;

        this._rawBodyData = new(namespaceStartCopyFromParams._rawBodyData);
    }
#pragma warning restore CS8618

    public NamespaceStartCopyFromParams(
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
    NamespaceStartCopyFromParams(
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
    public static NamespaceStartCopyFromParams FromRawUnchecked(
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

    public virtual bool Equals(NamespaceStartCopyFromParams? other)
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
                + string.Format("/v2/namespaces/{0}/async", this.Namespace)
        )
        {
            Query = string.IsNullOrEmpty(queryString)
                ? "stainless_overload=startCopyFrom"
                : ("stainless_overload=startCopyFrom&" + queryString),
        }.Uri;
    }

    internal override string RelativeUrl(ClientOptions options) =>
        string.Format("/v2/namespaces/{0}/async", this.Namespace)
        + "?stainless_overload=startCopyFrom";

    internal override HttpContent? BodyContent()
    {
        // The API expects the body wrapped in a `copy_from_namespace` key.
        var wrapped = new Dictionary<string, IReadOnlyDictionary<string, JsonElement>>
        {
            ["copy_from_namespace"] = this.RawBodyData,
        };
        return new ByteArrayContent(
            JsonSerializer.SerializeToUtf8Bytes(wrapped, ModelBase.SerializerOptions)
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
