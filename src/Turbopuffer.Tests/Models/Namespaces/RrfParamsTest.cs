using System.Collections.Generic;
using System.Text.Json;
using Turbopuffer.Core;
using Turbopuffer.Models.Namespaces;

namespace Turbopuffer.Tests.Models.Namespaces;

public class RrfParamsTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new RrfParams
        {
            MergeBy = ["string"],
            RankConstant = 1,
            Weights = [1],
        };

        List<string> expectedMergeBy = ["string"];
        long expectedRankConstant = 1;
        List<float> expectedWeights = [1];

        Assert.NotNull(model.MergeBy);
        Assert.Equal(expectedMergeBy.Count, model.MergeBy.Count);
        for (int i = 0; i < expectedMergeBy.Count; i++)
        {
            Assert.Equal(expectedMergeBy[i], model.MergeBy[i]);
        }
        Assert.Equal(expectedRankConstant, model.RankConstant);
        Assert.NotNull(model.Weights);
        Assert.Equal(expectedWeights.Count, model.Weights.Count);
        for (int i = 0; i < expectedWeights.Count; i++)
        {
            Assert.Equal(expectedWeights[i], model.Weights[i]);
        }
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new RrfParams
        {
            MergeBy = ["string"],
            RankConstant = 1,
            Weights = [1],
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<RrfParams>(json, ModelBase.SerializerOptions);

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new RrfParams
        {
            MergeBy = ["string"],
            RankConstant = 1,
            Weights = [1],
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<RrfParams>(
            element,
            ModelBase.SerializerOptions
        );
        Assert.NotNull(deserialized);

        List<string> expectedMergeBy = ["string"];
        long expectedRankConstant = 1;
        List<float> expectedWeights = [1];

        Assert.NotNull(deserialized.MergeBy);
        Assert.Equal(expectedMergeBy.Count, deserialized.MergeBy.Count);
        for (int i = 0; i < expectedMergeBy.Count; i++)
        {
            Assert.Equal(expectedMergeBy[i], deserialized.MergeBy[i]);
        }
        Assert.Equal(expectedRankConstant, deserialized.RankConstant);
        Assert.NotNull(deserialized.Weights);
        Assert.Equal(expectedWeights.Count, deserialized.Weights.Count);
        for (int i = 0; i < expectedWeights.Count; i++)
        {
            Assert.Equal(expectedWeights[i], deserialized.Weights[i]);
        }
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new RrfParams
        {
            MergeBy = ["string"],
            RankConstant = 1,
            Weights = [1],
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNonNullablePropertiesUnsetAreNotSet_Works()
    {
        var model = new RrfParams { };

        Assert.Null(model.MergeBy);
        Assert.False(model.RawData.ContainsKey("merge_by"));
        Assert.Null(model.RankConstant);
        Assert.False(model.RawData.ContainsKey("rank_constant"));
        Assert.Null(model.Weights);
        Assert.False(model.RawData.ContainsKey("weights"));
    }

    [Fact]
    public void OptionalNonNullablePropertiesUnsetValidation_Works()
    {
        var model = new RrfParams { };

        model.Validate();
    }

    [Fact]
    public void OptionalNonNullablePropertiesSetToNullAreNotSet_Works()
    {
        var model = new RrfParams
        {
            // Null should be interpreted as omitted for these properties
            MergeBy = null,
            RankConstant = null,
            Weights = null,
        };

        Assert.Null(model.MergeBy);
        Assert.False(model.RawData.ContainsKey("merge_by"));
        Assert.Null(model.RankConstant);
        Assert.False(model.RawData.ContainsKey("rank_constant"));
        Assert.Null(model.Weights);
        Assert.False(model.RawData.ContainsKey("weights"));
    }

    [Fact]
    public void OptionalNonNullablePropertiesSetToNullValidation_Works()
    {
        var model = new RrfParams
        {
            // Null should be interpreted as omitted for these properties
            MergeBy = null,
            RankConstant = null,
            Weights = null,
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new RrfParams
        {
            MergeBy = ["string"],
            RankConstant = 1,
            Weights = [1],
        };

        RrfParams copied = new(model);

        Assert.Equal(model, copied);
    }
}
