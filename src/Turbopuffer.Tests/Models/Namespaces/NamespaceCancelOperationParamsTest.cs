using System;
using Turbopuffer.Models.Namespaces;

namespace Turbopuffer.Tests.Models.Namespaces;

public class NamespaceCancelOperationParamsTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var parameters = new NamespaceCancelOperationParams
        {
            Namespace = "namespace",
            Token = "token",
        };

        string expectedNamespace = "namespace";
        string expectedToken = "token";

        Assert.Equal(expectedNamespace, parameters.Namespace);
        Assert.Equal(expectedToken, parameters.Token);
    }

    [Fact]
    public void Url_Works()
    {
        NamespaceCancelOperationParams parameters = new()
        {
            Namespace = "namespace",
            Token = "token",
        };

        var url = parameters.Url(new() { Region = "gcp-us-central1", ApiKey = "tpuf_A1..." });

        Assert.True(
            TestBase.UrisEqual(
                new Uri(
                    "https://gcp-us-central1.turbopuffer.com/v1/namespaces/namespace/operations/token"
                ),
                url
            )
        );
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var parameters = new NamespaceCancelOperationParams
        {
            Namespace = "namespace",
            Token = "token",
        };

        NamespaceCancelOperationParams copied = new(parameters);

        Assert.Equal(parameters, copied);
    }
}
