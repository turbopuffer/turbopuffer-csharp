using System;
using System.Collections.Generic;
using System.Text.Json;
using Turbopuffer.Core;
using Turbopuffer.Exceptions;
using Turbopuffer.Models.Namespaces;

namespace Turbopuffer.Tests.Models.Namespaces;

public class NamespaceMultiQueryParamsTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var parameters = new NamespaceMultiQueryParams
        {
            Namespace = "namespace",
            Queries =
            [
                new()
                {
                    AggregateBy = new Dictionary<string, JsonElement>()
                    {
                        { "foo", JsonSerializer.SerializeToElement("bar") },
                    },
                    ComputeAttributes = new Dictionary<string, JsonElement>()
                    {
                        { "foo", JsonSerializer.SerializeToElement("bar") },
                    },
                    DistanceMetric = DistanceMetric.CosineDistance,
                    ExcludeAttributes = ["string"],
                    Filters = JsonSerializer.Deserialize<JsonElement>("{}"),
                    GroupBy = [JsonSerializer.Deserialize<JsonElement>("{}")],
                    IncludeAttributes = true,
                    Limit = 0,
                    Offset = 0,
                    OrderBy = JsonSerializer.Deserialize<JsonElement>("{}"),
                    RankBy = JsonSerializer.Deserialize<JsonElement>("{}"),
                    TopK = 0,
                },
            ],
            Consistency = new NamespaceMultiQueryParamsConsistencyStrong(),
            Limit = 0,
            Offset = 0,
            RerankBy = JsonSerializer.Deserialize<JsonElement>("{}"),
            VectorEncoding = VectorEncoding.Float,
        };

        string expectedNamespace = "namespace";
        List<Query> expectedQueries =
        [
            new()
            {
                AggregateBy = new Dictionary<string, JsonElement>()
                {
                    { "foo", JsonSerializer.SerializeToElement("bar") },
                },
                ComputeAttributes = new Dictionary<string, JsonElement>()
                {
                    { "foo", JsonSerializer.SerializeToElement("bar") },
                },
                DistanceMetric = DistanceMetric.CosineDistance,
                ExcludeAttributes = ["string"],
                Filters = JsonSerializer.Deserialize<JsonElement>("{}"),
                GroupBy = [JsonSerializer.Deserialize<JsonElement>("{}")],
                IncludeAttributes = true,
                Limit = 0,
                Offset = 0,
                OrderBy = JsonSerializer.Deserialize<JsonElement>("{}"),
                RankBy = JsonSerializer.Deserialize<JsonElement>("{}"),
                TopK = 0,
            },
        ];
        NamespaceMultiQueryParamsConsistency expectedConsistency =
            new NamespaceMultiQueryParamsConsistencyStrong();
        NamespaceMultiQueryParamsLimit expectedLimit = 0;
        long expectedOffset = 0;
        JsonElement expectedRerankBy = JsonSerializer.Deserialize<JsonElement>("{}");
        ApiEnum<string, VectorEncoding> expectedVectorEncoding = VectorEncoding.Float;

        Assert.Equal(expectedNamespace, parameters.Namespace);
        Assert.Equal(expectedQueries.Count, parameters.Queries.Count);
        for (int i = 0; i < expectedQueries.Count; i++)
        {
            Assert.Equal(expectedQueries[i], parameters.Queries[i]);
        }
        Assert.Equal(expectedConsistency, parameters.Consistency);
        Assert.Equal(expectedLimit, parameters.Limit);
        Assert.Equal(expectedOffset, parameters.Offset);
        Assert.NotNull(parameters.RerankBy);
        Assert.True(JsonElement.DeepEquals(expectedRerankBy, parameters.RerankBy.Value));
        Assert.Equal(expectedVectorEncoding, parameters.VectorEncoding);
    }

    [Fact]
    public void OptionalNonNullableParamsUnsetAreNotSet_Works()
    {
        var parameters = new NamespaceMultiQueryParams
        {
            Namespace = "namespace",
            Queries =
            [
                new()
                {
                    AggregateBy = new Dictionary<string, JsonElement>()
                    {
                        { "foo", JsonSerializer.SerializeToElement("bar") },
                    },
                    ComputeAttributes = new Dictionary<string, JsonElement>()
                    {
                        { "foo", JsonSerializer.SerializeToElement("bar") },
                    },
                    DistanceMetric = DistanceMetric.CosineDistance,
                    ExcludeAttributes = ["string"],
                    Filters = JsonSerializer.Deserialize<JsonElement>("{}"),
                    GroupBy = [JsonSerializer.Deserialize<JsonElement>("{}")],
                    IncludeAttributes = true,
                    Limit = 0,
                    Offset = 0,
                    OrderBy = JsonSerializer.Deserialize<JsonElement>("{}"),
                    RankBy = JsonSerializer.Deserialize<JsonElement>("{}"),
                    TopK = 0,
                },
            ],
        };

        Assert.Null(parameters.Consistency);
        Assert.False(parameters.RawBodyData.ContainsKey("consistency"));
        Assert.Null(parameters.Limit);
        Assert.False(parameters.RawBodyData.ContainsKey("limit"));
        Assert.Null(parameters.Offset);
        Assert.False(parameters.RawBodyData.ContainsKey("offset"));
        Assert.Null(parameters.RerankBy);
        Assert.False(parameters.RawBodyData.ContainsKey("rerank_by"));
        Assert.Null(parameters.VectorEncoding);
        Assert.False(parameters.RawBodyData.ContainsKey("vector_encoding"));
    }

    [Fact]
    public void OptionalNonNullableParamsSetToNullAreNotSet_Works()
    {
        var parameters = new NamespaceMultiQueryParams
        {
            Namespace = "namespace",
            Queries =
            [
                new()
                {
                    AggregateBy = new Dictionary<string, JsonElement>()
                    {
                        { "foo", JsonSerializer.SerializeToElement("bar") },
                    },
                    ComputeAttributes = new Dictionary<string, JsonElement>()
                    {
                        { "foo", JsonSerializer.SerializeToElement("bar") },
                    },
                    DistanceMetric = DistanceMetric.CosineDistance,
                    ExcludeAttributes = ["string"],
                    Filters = JsonSerializer.Deserialize<JsonElement>("{}"),
                    GroupBy = [JsonSerializer.Deserialize<JsonElement>("{}")],
                    IncludeAttributes = true,
                    Limit = 0,
                    Offset = 0,
                    OrderBy = JsonSerializer.Deserialize<JsonElement>("{}"),
                    RankBy = JsonSerializer.Deserialize<JsonElement>("{}"),
                    TopK = 0,
                },
            ],

            // Null should be interpreted as omitted for these properties
            Consistency = null,
            Limit = null,
            Offset = null,
            RerankBy = null,
            VectorEncoding = null,
        };

        Assert.Null(parameters.Consistency);
        Assert.False(parameters.RawBodyData.ContainsKey("consistency"));
        Assert.Null(parameters.Limit);
        Assert.False(parameters.RawBodyData.ContainsKey("limit"));
        Assert.Null(parameters.Offset);
        Assert.False(parameters.RawBodyData.ContainsKey("offset"));
        Assert.Null(parameters.RerankBy);
        Assert.False(parameters.RawBodyData.ContainsKey("rerank_by"));
        Assert.Null(parameters.VectorEncoding);
        Assert.False(parameters.RawBodyData.ContainsKey("vector_encoding"));
    }

    [Fact]
    public void Url_Works()
    {
        NamespaceMultiQueryParams parameters = new()
        {
            Namespace = "namespace",
            Queries =
            [
                new()
                {
                    AggregateBy = new Dictionary<string, JsonElement>()
                    {
                        { "foo", JsonSerializer.SerializeToElement("bar") },
                    },
                    ComputeAttributes = new Dictionary<string, JsonElement>()
                    {
                        { "foo", JsonSerializer.SerializeToElement("bar") },
                    },
                    DistanceMetric = DistanceMetric.CosineDistance,
                    ExcludeAttributes = ["string"],
                    Filters = JsonSerializer.Deserialize<JsonElement>("{}"),
                    GroupBy = [JsonSerializer.Deserialize<JsonElement>("{}")],
                    IncludeAttributes = true,
                    Limit = 0,
                    Offset = 0,
                    OrderBy = JsonSerializer.Deserialize<JsonElement>("{}"),
                    RankBy = JsonSerializer.Deserialize<JsonElement>("{}"),
                    TopK = 0,
                },
            ],
        };

        var url = parameters.Url(new() { Region = "gcp-us-central1", ApiKey = "tpuf_A1..." });

        Assert.True(
            TestBase.UrisEqual(
                new Uri(
                    "https://gcp-us-central1.turbopuffer.com/v2/namespaces/namespace/query?stainless_overload=multiQuery"
                ),
                url
            )
        );
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var parameters = new NamespaceMultiQueryParams
        {
            Namespace = "namespace",
            Queries =
            [
                new()
                {
                    AggregateBy = new Dictionary<string, JsonElement>()
                    {
                        { "foo", JsonSerializer.SerializeToElement("bar") },
                    },
                    ComputeAttributes = new Dictionary<string, JsonElement>()
                    {
                        { "foo", JsonSerializer.SerializeToElement("bar") },
                    },
                    DistanceMetric = DistanceMetric.CosineDistance,
                    ExcludeAttributes = ["string"],
                    Filters = JsonSerializer.Deserialize<JsonElement>("{}"),
                    GroupBy = [JsonSerializer.Deserialize<JsonElement>("{}")],
                    IncludeAttributes = true,
                    Limit = 0,
                    Offset = 0,
                    OrderBy = JsonSerializer.Deserialize<JsonElement>("{}"),
                    RankBy = JsonSerializer.Deserialize<JsonElement>("{}"),
                    TopK = 0,
                },
            ],
            Consistency = new NamespaceMultiQueryParamsConsistencyStrong(),
            Limit = 0,
            Offset = 0,
            RerankBy = JsonSerializer.Deserialize<JsonElement>("{}"),
            VectorEncoding = VectorEncoding.Float,
        };

        NamespaceMultiQueryParams copied = new(parameters);

        Assert.Equal(parameters, copied);
    }
}

public class QueryTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new Query
        {
            AggregateBy = new Dictionary<string, JsonElement>()
            {
                { "foo", JsonSerializer.SerializeToElement("bar") },
            },
            ComputeAttributes = new Dictionary<string, JsonElement>()
            {
                { "foo", JsonSerializer.SerializeToElement("bar") },
            },
            DistanceMetric = DistanceMetric.CosineDistance,
            ExcludeAttributes = ["string"],
            Filters = JsonSerializer.Deserialize<JsonElement>("{}"),
            GroupBy = [JsonSerializer.Deserialize<JsonElement>("{}")],
            IncludeAttributes = true,
            Limit = 0,
            Offset = 0,
            OrderBy = JsonSerializer.Deserialize<JsonElement>("{}"),
            RankBy = JsonSerializer.Deserialize<JsonElement>("{}"),
            TopK = 0,
        };

        Dictionary<string, JsonElement> expectedAggregateBy = new()
        {
            { "foo", JsonSerializer.SerializeToElement("bar") },
        };
        Dictionary<string, JsonElement> expectedComputeAttributes = new()
        {
            { "foo", JsonSerializer.SerializeToElement("bar") },
        };
        ApiEnum<string, DistanceMetric> expectedDistanceMetric = DistanceMetric.CosineDistance;
        List<string> expectedExcludeAttributes = ["string"];
        JsonElement expectedFilters = JsonSerializer.Deserialize<JsonElement>("{}");
        List<JsonElement> expectedGroupBy = [JsonSerializer.Deserialize<JsonElement>("{}")];
        IncludeAttributes expectedIncludeAttributes = true;
        QueryLimit expectedLimit = 0;
        long expectedOffset = 0;
        JsonElement expectedOrderBy = JsonSerializer.Deserialize<JsonElement>("{}");
        JsonElement expectedRankBy = JsonSerializer.Deserialize<JsonElement>("{}");
        long expectedTopK = 0;

        Assert.NotNull(model.AggregateBy);
        Assert.Equal(expectedAggregateBy.Count, model.AggregateBy.Count);
        foreach (var item in expectedAggregateBy)
        {
            Assert.True(model.AggregateBy.TryGetValue(item.Key, out var value));

            Assert.True(JsonElement.DeepEquals(value, model.AggregateBy[item.Key]));
        }
        Assert.NotNull(model.ComputeAttributes);
        Assert.Equal(expectedComputeAttributes.Count, model.ComputeAttributes.Count);
        foreach (var item in expectedComputeAttributes)
        {
            Assert.True(model.ComputeAttributes.TryGetValue(item.Key, out var value));

            Assert.True(JsonElement.DeepEquals(value, model.ComputeAttributes[item.Key]));
        }
        Assert.Equal(expectedDistanceMetric, model.DistanceMetric);
        Assert.NotNull(model.ExcludeAttributes);
        Assert.Equal(expectedExcludeAttributes.Count, model.ExcludeAttributes.Count);
        for (int i = 0; i < expectedExcludeAttributes.Count; i++)
        {
            Assert.Equal(expectedExcludeAttributes[i], model.ExcludeAttributes[i]);
        }
        Assert.NotNull(model.Filters);
        Assert.True(JsonElement.DeepEquals(expectedFilters, model.Filters.Value));
        Assert.NotNull(model.GroupBy);
        Assert.Equal(expectedGroupBy.Count, model.GroupBy.Count);
        for (int i = 0; i < expectedGroupBy.Count; i++)
        {
            Assert.True(JsonElement.DeepEquals(expectedGroupBy[i], model.GroupBy[i]));
        }
        Assert.Equal(expectedIncludeAttributes, model.IncludeAttributes);
        Assert.Equal(expectedLimit, model.Limit);
        Assert.Equal(expectedOffset, model.Offset);
        Assert.NotNull(model.OrderBy);
        Assert.True(JsonElement.DeepEquals(expectedOrderBy, model.OrderBy.Value));
        Assert.NotNull(model.RankBy);
        Assert.True(JsonElement.DeepEquals(expectedRankBy, model.RankBy.Value));
        Assert.Equal(expectedTopK, model.TopK);
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new Query
        {
            AggregateBy = new Dictionary<string, JsonElement>()
            {
                { "foo", JsonSerializer.SerializeToElement("bar") },
            },
            ComputeAttributes = new Dictionary<string, JsonElement>()
            {
                { "foo", JsonSerializer.SerializeToElement("bar") },
            },
            DistanceMetric = DistanceMetric.CosineDistance,
            ExcludeAttributes = ["string"],
            Filters = JsonSerializer.Deserialize<JsonElement>("{}"),
            GroupBy = [JsonSerializer.Deserialize<JsonElement>("{}")],
            IncludeAttributes = true,
            Limit = 0,
            Offset = 0,
            OrderBy = JsonSerializer.Deserialize<JsonElement>("{}"),
            RankBy = JsonSerializer.Deserialize<JsonElement>("{}"),
            TopK = 0,
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Query>(json, ModelBase.SerializerOptions);

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new Query
        {
            AggregateBy = new Dictionary<string, JsonElement>()
            {
                { "foo", JsonSerializer.SerializeToElement("bar") },
            },
            ComputeAttributes = new Dictionary<string, JsonElement>()
            {
                { "foo", JsonSerializer.SerializeToElement("bar") },
            },
            DistanceMetric = DistanceMetric.CosineDistance,
            ExcludeAttributes = ["string"],
            Filters = JsonSerializer.Deserialize<JsonElement>("{}"),
            GroupBy = [JsonSerializer.Deserialize<JsonElement>("{}")],
            IncludeAttributes = true,
            Limit = 0,
            Offset = 0,
            OrderBy = JsonSerializer.Deserialize<JsonElement>("{}"),
            RankBy = JsonSerializer.Deserialize<JsonElement>("{}"),
            TopK = 0,
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Query>(element, ModelBase.SerializerOptions);
        Assert.NotNull(deserialized);

        Dictionary<string, JsonElement> expectedAggregateBy = new()
        {
            { "foo", JsonSerializer.SerializeToElement("bar") },
        };
        Dictionary<string, JsonElement> expectedComputeAttributes = new()
        {
            { "foo", JsonSerializer.SerializeToElement("bar") },
        };
        ApiEnum<string, DistanceMetric> expectedDistanceMetric = DistanceMetric.CosineDistance;
        List<string> expectedExcludeAttributes = ["string"];
        JsonElement expectedFilters = JsonSerializer.Deserialize<JsonElement>("{}");
        List<JsonElement> expectedGroupBy = [JsonSerializer.Deserialize<JsonElement>("{}")];
        IncludeAttributes expectedIncludeAttributes = true;
        QueryLimit expectedLimit = 0;
        long expectedOffset = 0;
        JsonElement expectedOrderBy = JsonSerializer.Deserialize<JsonElement>("{}");
        JsonElement expectedRankBy = JsonSerializer.Deserialize<JsonElement>("{}");
        long expectedTopK = 0;

        Assert.NotNull(deserialized.AggregateBy);
        Assert.Equal(expectedAggregateBy.Count, deserialized.AggregateBy.Count);
        foreach (var item in expectedAggregateBy)
        {
            Assert.True(deserialized.AggregateBy.TryGetValue(item.Key, out var value));

            Assert.True(JsonElement.DeepEquals(value, deserialized.AggregateBy[item.Key]));
        }
        Assert.NotNull(deserialized.ComputeAttributes);
        Assert.Equal(expectedComputeAttributes.Count, deserialized.ComputeAttributes.Count);
        foreach (var item in expectedComputeAttributes)
        {
            Assert.True(deserialized.ComputeAttributes.TryGetValue(item.Key, out var value));

            Assert.True(JsonElement.DeepEquals(value, deserialized.ComputeAttributes[item.Key]));
        }
        Assert.Equal(expectedDistanceMetric, deserialized.DistanceMetric);
        Assert.NotNull(deserialized.ExcludeAttributes);
        Assert.Equal(expectedExcludeAttributes.Count, deserialized.ExcludeAttributes.Count);
        for (int i = 0; i < expectedExcludeAttributes.Count; i++)
        {
            Assert.Equal(expectedExcludeAttributes[i], deserialized.ExcludeAttributes[i]);
        }
        Assert.NotNull(deserialized.Filters);
        Assert.True(JsonElement.DeepEquals(expectedFilters, deserialized.Filters.Value));
        Assert.NotNull(deserialized.GroupBy);
        Assert.Equal(expectedGroupBy.Count, deserialized.GroupBy.Count);
        for (int i = 0; i < expectedGroupBy.Count; i++)
        {
            Assert.True(JsonElement.DeepEquals(expectedGroupBy[i], deserialized.GroupBy[i]));
        }
        Assert.Equal(expectedIncludeAttributes, deserialized.IncludeAttributes);
        Assert.Equal(expectedLimit, deserialized.Limit);
        Assert.Equal(expectedOffset, deserialized.Offset);
        Assert.NotNull(deserialized.OrderBy);
        Assert.True(JsonElement.DeepEquals(expectedOrderBy, deserialized.OrderBy.Value));
        Assert.NotNull(deserialized.RankBy);
        Assert.True(JsonElement.DeepEquals(expectedRankBy, deserialized.RankBy.Value));
        Assert.Equal(expectedTopK, deserialized.TopK);
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new Query
        {
            AggregateBy = new Dictionary<string, JsonElement>()
            {
                { "foo", JsonSerializer.SerializeToElement("bar") },
            },
            ComputeAttributes = new Dictionary<string, JsonElement>()
            {
                { "foo", JsonSerializer.SerializeToElement("bar") },
            },
            DistanceMetric = DistanceMetric.CosineDistance,
            ExcludeAttributes = ["string"],
            Filters = JsonSerializer.Deserialize<JsonElement>("{}"),
            GroupBy = [JsonSerializer.Deserialize<JsonElement>("{}")],
            IncludeAttributes = true,
            Limit = 0,
            Offset = 0,
            OrderBy = JsonSerializer.Deserialize<JsonElement>("{}"),
            RankBy = JsonSerializer.Deserialize<JsonElement>("{}"),
            TopK = 0,
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNonNullablePropertiesUnsetAreNotSet_Works()
    {
        var model = new Query { };

        Assert.Null(model.AggregateBy);
        Assert.False(model.RawData.ContainsKey("aggregate_by"));
        Assert.Null(model.ComputeAttributes);
        Assert.False(model.RawData.ContainsKey("compute_attributes"));
        Assert.Null(model.DistanceMetric);
        Assert.False(model.RawData.ContainsKey("distance_metric"));
        Assert.Null(model.ExcludeAttributes);
        Assert.False(model.RawData.ContainsKey("exclude_attributes"));
        Assert.Null(model.Filters);
        Assert.False(model.RawData.ContainsKey("filters"));
        Assert.Null(model.GroupBy);
        Assert.False(model.RawData.ContainsKey("group_by"));
        Assert.Null(model.IncludeAttributes);
        Assert.False(model.RawData.ContainsKey("include_attributes"));
        Assert.Null(model.Limit);
        Assert.False(model.RawData.ContainsKey("limit"));
        Assert.Null(model.Offset);
        Assert.False(model.RawData.ContainsKey("offset"));
        Assert.Null(model.OrderBy);
        Assert.False(model.RawData.ContainsKey("order_by"));
        Assert.Null(model.RankBy);
        Assert.False(model.RawData.ContainsKey("rank_by"));
        Assert.Null(model.TopK);
        Assert.False(model.RawData.ContainsKey("top_k"));
    }

    [Fact]
    public void OptionalNonNullablePropertiesUnsetValidation_Works()
    {
        var model = new Query { };

        model.Validate();
    }

    [Fact]
    public void OptionalNonNullablePropertiesSetToNullAreNotSet_Works()
    {
        var model = new Query
        {
            // Null should be interpreted as omitted for these properties
            AggregateBy = null,
            ComputeAttributes = null,
            DistanceMetric = null,
            ExcludeAttributes = null,
            Filters = null,
            GroupBy = null,
            IncludeAttributes = null,
            Limit = null,
            Offset = null,
            OrderBy = null,
            RankBy = null,
            TopK = null,
        };

        Assert.Null(model.AggregateBy);
        Assert.False(model.RawData.ContainsKey("aggregate_by"));
        Assert.Null(model.ComputeAttributes);
        Assert.False(model.RawData.ContainsKey("compute_attributes"));
        Assert.Null(model.DistanceMetric);
        Assert.False(model.RawData.ContainsKey("distance_metric"));
        Assert.Null(model.ExcludeAttributes);
        Assert.False(model.RawData.ContainsKey("exclude_attributes"));
        Assert.Null(model.Filters);
        Assert.False(model.RawData.ContainsKey("filters"));
        Assert.Null(model.GroupBy);
        Assert.False(model.RawData.ContainsKey("group_by"));
        Assert.Null(model.IncludeAttributes);
        Assert.False(model.RawData.ContainsKey("include_attributes"));
        Assert.Null(model.Limit);
        Assert.False(model.RawData.ContainsKey("limit"));
        Assert.Null(model.Offset);
        Assert.False(model.RawData.ContainsKey("offset"));
        Assert.Null(model.OrderBy);
        Assert.False(model.RawData.ContainsKey("order_by"));
        Assert.Null(model.RankBy);
        Assert.False(model.RawData.ContainsKey("rank_by"));
        Assert.Null(model.TopK);
        Assert.False(model.RawData.ContainsKey("top_k"));
    }

    [Fact]
    public void OptionalNonNullablePropertiesSetToNullValidation_Works()
    {
        var model = new Query
        {
            // Null should be interpreted as omitted for these properties
            AggregateBy = null,
            ComputeAttributes = null,
            DistanceMetric = null,
            ExcludeAttributes = null,
            Filters = null,
            GroupBy = null,
            IncludeAttributes = null,
            Limit = null,
            Offset = null,
            OrderBy = null,
            RankBy = null,
            TopK = null,
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new Query
        {
            AggregateBy = new Dictionary<string, JsonElement>()
            {
                { "foo", JsonSerializer.SerializeToElement("bar") },
            },
            ComputeAttributes = new Dictionary<string, JsonElement>()
            {
                { "foo", JsonSerializer.SerializeToElement("bar") },
            },
            DistanceMetric = DistanceMetric.CosineDistance,
            ExcludeAttributes = ["string"],
            Filters = JsonSerializer.Deserialize<JsonElement>("{}"),
            GroupBy = [JsonSerializer.Deserialize<JsonElement>("{}")],
            IncludeAttributes = true,
            Limit = 0,
            Offset = 0,
            OrderBy = JsonSerializer.Deserialize<JsonElement>("{}"),
            RankBy = JsonSerializer.Deserialize<JsonElement>("{}"),
            TopK = 0,
        };

        Query copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class QueryLimitTest : TestBase
{
    [Fact]
    public void LongValidationWorks()
    {
        QueryLimit value = 0;
        value.Validate();
    }

    [Fact]
    public void LimitValidationWorks()
    {
        QueryLimit value = new NamespaceLimit()
        {
            Total = 0,
            MaxDistance = 0,
            Per = new() { Attributes = ["string"], Limit = 0 },
        };
        value.Validate();
    }

    [Fact]
    public void LongSerializationRoundtripWorks()
    {
        QueryLimit value = 0;
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<QueryLimit>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void LimitSerializationRoundtripWorks()
    {
        QueryLimit value = new NamespaceLimit()
        {
            Total = 0,
            MaxDistance = 0,
            Per = new() { Attributes = ["string"], Limit = 0 },
        };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<QueryLimit>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }
}

public class NamespaceMultiQueryParamsConsistencyTest : TestBase
{
    [Fact]
    public void StrongValidationWorks()
    {
        NamespaceMultiQueryParamsConsistency value =
            new NamespaceMultiQueryParamsConsistencyStrong();
        value.Validate();
    }

    [Fact]
    public void EventualValidationWorks()
    {
        NamespaceMultiQueryParamsConsistency value =
            new NamespaceMultiQueryParamsConsistencyEventual() { MaxStalenessSeconds = 1 };
        value.Validate();
    }

    [Fact]
    public void StrongSerializationRoundtripWorks()
    {
        NamespaceMultiQueryParamsConsistency value =
            new NamespaceMultiQueryParamsConsistencyStrong();
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<NamespaceMultiQueryParamsConsistency>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void EventualSerializationRoundtripWorks()
    {
        NamespaceMultiQueryParamsConsistency value =
            new NamespaceMultiQueryParamsConsistencyEventual() { MaxStalenessSeconds = 1 };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<NamespaceMultiQueryParamsConsistency>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }
}

public class NamespaceMultiQueryParamsConsistencyStrongTest : TestBase
{
    [Fact]
    public void DefaultValidation_Works()
    {
        var constant = new NamespaceMultiQueryParamsConsistencyStrong();
        constant.Validate();
    }

    [Fact]
    public void ValidConstantValidation_Works()
    {
        var constant = JsonSerializer.Deserialize<NamespaceMultiQueryParamsConsistencyStrong>(
            JsonSerializer.Deserialize<JsonElement>(
                """
                {
                  "level": "strong"
                }
                """
            ),
            ModelBase.SerializerOptions
        );

        Assert.NotNull(constant);
        constant.Validate();
    }

    [Fact]
    public void InvalidConstantValidationThrows_Works()
    {
        var constant = JsonSerializer.Deserialize<NamespaceMultiQueryParamsConsistencyStrong>(
            JsonSerializer.SerializeToElement("invalid value"),
            ModelBase.SerializerOptions
        );

        Assert.NotNull(constant);
        Assert.Throws<TurbopufferInvalidDataException>(() => constant.Validate());
    }

    [Fact]
    public void DefaultRoundtrip_Works()
    {
        var constant = new NamespaceMultiQueryParamsConsistencyStrong();
        string element = JsonSerializer.Serialize(constant, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<NamespaceMultiQueryParamsConsistencyStrong>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(constant, deserialized);
    }

    [Fact]
    public void ValidConstantRoundtrip_Works()
    {
        var constant = JsonSerializer.Deserialize<NamespaceMultiQueryParamsConsistencyStrong>(
            JsonSerializer.Deserialize<JsonElement>(
                """
                {
                  "level": "strong"
                }
                """
            ),
            ModelBase.SerializerOptions
        );
        string element = JsonSerializer.Serialize(constant, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<NamespaceMultiQueryParamsConsistencyStrong>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(constant, deserialized);
    }

    [Fact]
    public void InvalidConstantRoundtrip_Works()
    {
        var constant = JsonSerializer.Deserialize<NamespaceMultiQueryParamsConsistencyStrong>(
            JsonSerializer.SerializeToElement("invalid value"),
            ModelBase.SerializerOptions
        );
        string element = JsonSerializer.Serialize(constant, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<NamespaceMultiQueryParamsConsistencyStrong>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(constant, deserialized);
    }
}

public class NamespaceMultiQueryParamsConsistencyEventualTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new NamespaceMultiQueryParamsConsistencyEventual { MaxStalenessSeconds = 1 };

        JsonElement expectedLevel = JsonSerializer.SerializeToElement("eventual");
        long expectedMaxStalenessSeconds = 1;

        Assert.True(JsonElement.DeepEquals(expectedLevel, model.Level));
        Assert.Equal(expectedMaxStalenessSeconds, model.MaxStalenessSeconds);
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new NamespaceMultiQueryParamsConsistencyEventual { MaxStalenessSeconds = 1 };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<NamespaceMultiQueryParamsConsistencyEventual>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new NamespaceMultiQueryParamsConsistencyEventual { MaxStalenessSeconds = 1 };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<NamespaceMultiQueryParamsConsistencyEventual>(
            element,
            ModelBase.SerializerOptions
        );
        Assert.NotNull(deserialized);

        JsonElement expectedLevel = JsonSerializer.SerializeToElement("eventual");
        long expectedMaxStalenessSeconds = 1;

        Assert.True(JsonElement.DeepEquals(expectedLevel, deserialized.Level));
        Assert.Equal(expectedMaxStalenessSeconds, deserialized.MaxStalenessSeconds);
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new NamespaceMultiQueryParamsConsistencyEventual { MaxStalenessSeconds = 1 };

        model.Validate();
    }

    [Fact]
    public void OptionalNonNullablePropertiesUnsetAreNotSet_Works()
    {
        var model = new NamespaceMultiQueryParamsConsistencyEventual { };

        Assert.Null(model.MaxStalenessSeconds);
        Assert.False(model.RawData.ContainsKey("max_staleness_seconds"));
    }

    [Fact]
    public void OptionalNonNullablePropertiesUnsetValidation_Works()
    {
        var model = new NamespaceMultiQueryParamsConsistencyEventual { };

        model.Validate();
    }

    [Fact]
    public void OptionalNonNullablePropertiesSetToNullAreNotSet_Works()
    {
        var model = new NamespaceMultiQueryParamsConsistencyEventual
        {
            // Null should be interpreted as omitted for these properties
            MaxStalenessSeconds = null,
        };

        Assert.Null(model.MaxStalenessSeconds);
        Assert.False(model.RawData.ContainsKey("max_staleness_seconds"));
    }

    [Fact]
    public void OptionalNonNullablePropertiesSetToNullValidation_Works()
    {
        var model = new NamespaceMultiQueryParamsConsistencyEventual
        {
            // Null should be interpreted as omitted for these properties
            MaxStalenessSeconds = null,
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new NamespaceMultiQueryParamsConsistencyEventual { MaxStalenessSeconds = 1 };

        NamespaceMultiQueryParamsConsistencyEventual copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class NamespaceMultiQueryParamsLimitTest : TestBase
{
    [Fact]
    public void LongValidationWorks()
    {
        NamespaceMultiQueryParamsLimit value = 0;
        value.Validate();
    }

    [Fact]
    public void RerankValidationWorks()
    {
        NamespaceMultiQueryParamsLimit value = new RerankLimit(0);
        value.Validate();
    }

    [Fact]
    public void LongSerializationRoundtripWorks()
    {
        NamespaceMultiQueryParamsLimit value = 0;
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<NamespaceMultiQueryParamsLimit>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void RerankSerializationRoundtripWorks()
    {
        NamespaceMultiQueryParamsLimit value = new RerankLimit(0);
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<NamespaceMultiQueryParamsLimit>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }
}
