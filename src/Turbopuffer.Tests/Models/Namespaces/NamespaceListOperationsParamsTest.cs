using System;
using Turbopuffer.Models.Namespaces;

namespace Turbopuffer.Tests.Models.Namespaces;

public class NamespaceListOperationsParamsTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var parameters = new NamespaceListOperationsParams
        {
            Namespace = "namespace",
            Cursor = "cursor",
            PageSize = 1,
        };

        string expectedNamespace = "namespace";
        string expectedCursor = "cursor";
        int expectedPageSize = 1;

        Assert.Equal(expectedNamespace, parameters.Namespace);
        Assert.Equal(expectedCursor, parameters.Cursor);
        Assert.Equal(expectedPageSize, parameters.PageSize);
    }

    [Fact]
    public void OptionalNonNullableParamsUnsetAreNotSet_Works()
    {
        var parameters = new NamespaceListOperationsParams { Namespace = "namespace" };

        Assert.Null(parameters.Cursor);
        Assert.False(parameters.RawQueryData.ContainsKey("cursor"));
        Assert.Null(parameters.PageSize);
        Assert.False(parameters.RawQueryData.ContainsKey("page_size"));
    }

    [Fact]
    public void OptionalNonNullableParamsSetToNullAreNotSet_Works()
    {
        var parameters = new NamespaceListOperationsParams
        {
            Namespace = "namespace",

            // Null should be interpreted as omitted for these properties
            Cursor = null,
            PageSize = null,
        };

        Assert.Null(parameters.Cursor);
        Assert.False(parameters.RawQueryData.ContainsKey("cursor"));
        Assert.Null(parameters.PageSize);
        Assert.False(parameters.RawQueryData.ContainsKey("page_size"));
    }

    [Fact]
    public void Url_Works()
    {
        NamespaceListOperationsParams parameters = new()
        {
            Namespace = "namespace",
            Cursor = "cursor",
            PageSize = 1,
        };

        var url = parameters.Url(new() { Region = "gcp-us-central1", ApiKey = "tpuf_A1..." });

        Assert.True(
            TestBase.UrisEqual(
                new Uri(
                    "https://gcp-us-central1.turbopuffer.com/v1/namespaces/namespace/operations?cursor=cursor&page_size=1"
                ),
                url
            )
        );
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var parameters = new NamespaceListOperationsParams
        {
            Namespace = "namespace",
            Cursor = "cursor",
            PageSize = 1,
        };

        NamespaceListOperationsParams copied = new(parameters);

        Assert.Equal(parameters, copied);
    }
}
