using System.Collections.Generic;
using System.Text.Json;
using Turbopuffer.Core;
using Turbopuffer.Models.Namespaces;

namespace Turbopuffer.Tests.Models.Namespaces;

// Covers expressions in `aggregate_by` and `group_by`.
public class AggregateExprTest : TestBase
{
    static JsonElement Json(string json) => JsonSerializer.Deserialize<JsonElement>(json);

    // Compare with values that are exact in binary: on .NET Framework,
    // System.Text.Json writes 0.99 as 0.98999999999999999.
    static void AssertJson(string expected, JsonElement actual) =>
        Assert.True(JsonElement.DeepEquals(Json(expected), actual), actual.GetRawText());

    [Fact]
    public void QueryParams_AggregateExpressions_Serialize()
    {
        var parameters = new NamespaceQueryParams
        {
            Namespace = "namespace",
            AggregateBy = new Dictionary<string, AggregateBy>
            {
                { "count", AggregateBy.Count() },
                { "total", AggregateBy.Sum("price") },
                { "total_explicit", AggregateBy.Sum(AggregateExpr.Attr("price")) },
                {
                    "avg_duration_ms",
                    AggregateBy.Avg(AggregateExpr.Sub("finished_at", "created_at"))
                },
                { "p50", AggregateBy.ApproxPercentile(AggregateExpr.Mul("price", 100), 0.5) },
                {
                    "ratio",
                    AggregateBy.Max(AggregateExpr.Div("total", AggregateExpr.Greatest("count", 1)))
                },
                {
                    "bonus",
                    AggregateBy.Sum(
                        AggregateExpr.Add("quantity", AggregateExpr.Cast(NumericType.INT, "bonus"))
                    )
                },
                { "tags", AggregateBy.CountDistinct("tag") },
            },
            GroupBy =
            [
                "region",
                GroupBy.Expr(
                    "hour",
                    GroupByFunction.AggregateExpr(
                        AggregateExpr.DateTrunc(DateUnit.HOUR, "created_at")
                    )
                ),
                GroupBy.Expr("tag", GroupByFunction.ForEachUnique("tags")),
            ],
        };

        AssertJson(
            """
            {
                "count": ["Count"],
                "total": ["Sum", "price"],
                "total_explicit": ["Sum", "price"],
                "avg_duration_ms": ["Avg", ["Sub", "finished_at", "created_at"]],
                "p50": ["ApproxPercentile", ["Mul", "price", 100], 0.5],
                "ratio": ["Max", ["Div", "total", ["Greatest", "count", 1]]],
                "bonus": ["Sum", ["Add", "quantity", ["Cast", "int", "bonus"]]],
                "tags": ["CountDistinct", "tag"]
            }
            """,
            parameters.RawBodyData["aggregate_by"]
        );
        AssertJson(
            """
            [
                "region",
                {"hour": ["DateTrunc", "hour", "created_at"]},
                {"tag": ["ForEachUnique", "tags"]}
            ]
            """,
            parameters.RawBodyData["group_by"]
        );
    }
}
