using System.Text.Json;
using Turbopuffer.Core;
using Turbopuffer.Models.Namespaces;

namespace Turbopuffer.Tests.Models.Namespaces;

// Covers `order_by`, which custom code types as `RankBy` like `rank_by`.
public class OrderByParamsTest : TestBase
{
    static JsonElement Json(string json) => JsonSerializer.Deserialize<JsonElement>(json);

    static JsonElement Serialized<T>(T value) =>
        JsonSerializer.SerializeToElement(value, ModelBase.SerializerOptions);

    static void AssertJson(string expected, JsonElement actual) =>
        Assert.True(JsonElement.DeepEquals(Json(expected), actual), actual.GetRawText());

    [Fact]
    public void QueryParams_OrderBy_Works()
    {
        var parameters = new NamespaceQueryParams
        {
            Namespace = "namespace",
            OrderBy = new RankByAttribute("ts", RankByAttributeOrder.DESC),
        };

        AssertJson("""["ts", "desc"]""", parameters.RawBodyData["order_by"]);
        AssertJson("""["ts", "desc"]""", Serialized(parameters.OrderBy!));
        Assert.Null(parameters.RankBy);
    }

    [Fact]
    public void QueryParams_OrderByUnset_IsNotSet()
    {
        var parameters = new NamespaceQueryParams { Namespace = "namespace" };

        Assert.Null(parameters.OrderBy);
        Assert.False(parameters.RawBodyData.ContainsKey("order_by"));
    }

    [Fact]
    public void ExplainQueryParams_OrderBy_Works()
    {
        var parameters = new NamespaceExplainQueryParams
        {
            Namespace = "namespace",
            OrderBy = new RankByRaw(Json("""["ts", "asc"]""")),
        };

        AssertJson("""["ts", "asc"]""", parameters.RawBodyData["order_by"]);
        AssertJson("""["ts", "asc"]""", Serialized(parameters.OrderBy!));
    }

    [Fact]
    public void MultiQueryParams_OrderBy_Works()
    {
        var parameters = new NamespaceMultiQueryParams
        {
            Namespace = "namespace",
            Queries = [new() { OrderBy = new RankByAttribute("ts", RankByAttributeOrder.ASC) }],
        };

        AssertJson("""[{"order_by": ["ts", "asc"]}]""", parameters.RawBodyData["queries"]);
        AssertJson("""["ts", "asc"]""", Serialized(parameters.Queries[0].OrderBy!));
    }
}
