using System;
using System.Text.Json;
using Turbopuffer.Core;
using Turbopuffer.Models.Namespaces;

namespace Turbopuffer.Tests.Models.Namespaces;

public class OperationTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new Operation
        {
            Token = "token",
            StartTime = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Status = OperationSummaryStatus.Running,
            Type = "type",
            FinishTime = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Progress = "progress",
            Result = new OperationResultSuccess(JsonSerializer.Deserialize<JsonElement>("{}")),
        };

        string expectedToken = "token";
        DateTimeOffset expectedStartTime = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z");
        ApiEnum<string, OperationSummaryStatus> expectedStatus = OperationSummaryStatus.Running;
        string expectedType = "type";
        DateTimeOffset expectedFinishTime = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z");
        string expectedProgress = "progress";
        OperationResult expectedResult = new OperationResultSuccess(
            JsonSerializer.Deserialize<JsonElement>("{}")
        );

        Assert.Equal(expectedToken, model.Token);
        Assert.Equal(expectedStartTime, model.StartTime);
        Assert.Equal(expectedStatus, model.Status);
        Assert.Equal(expectedType, model.Type);
        Assert.Equal(expectedFinishTime, model.FinishTime);
        Assert.Equal(expectedProgress, model.Progress);
        Assert.Equal(expectedResult, model.Result);
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new Operation
        {
            Token = "token",
            StartTime = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Status = OperationSummaryStatus.Running,
            Type = "type",
            FinishTime = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Progress = "progress",
            Result = new OperationResultSuccess(JsonSerializer.Deserialize<JsonElement>("{}")),
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Operation>(json, ModelBase.SerializerOptions);

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new Operation
        {
            Token = "token",
            StartTime = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Status = OperationSummaryStatus.Running,
            Type = "type",
            FinishTime = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Progress = "progress",
            Result = new OperationResultSuccess(JsonSerializer.Deserialize<JsonElement>("{}")),
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Operation>(
            element,
            ModelBase.SerializerOptions
        );
        Assert.NotNull(deserialized);

        string expectedToken = "token";
        DateTimeOffset expectedStartTime = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z");
        ApiEnum<string, OperationSummaryStatus> expectedStatus = OperationSummaryStatus.Running;
        string expectedType = "type";
        DateTimeOffset expectedFinishTime = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z");
        string expectedProgress = "progress";
        OperationResult expectedResult = new OperationResultSuccess(
            JsonSerializer.Deserialize<JsonElement>("{}")
        );

        Assert.Equal(expectedToken, deserialized.Token);
        Assert.Equal(expectedStartTime, deserialized.StartTime);
        Assert.Equal(expectedStatus, deserialized.Status);
        Assert.Equal(expectedType, deserialized.Type);
        Assert.Equal(expectedFinishTime, deserialized.FinishTime);
        Assert.Equal(expectedProgress, deserialized.Progress);
        Assert.Equal(expectedResult, deserialized.Result);
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new Operation
        {
            Token = "token",
            StartTime = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Status = OperationSummaryStatus.Running,
            Type = "type",
            FinishTime = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Progress = "progress",
            Result = new OperationResultSuccess(JsonSerializer.Deserialize<JsonElement>("{}")),
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNonNullablePropertiesUnsetAreNotSet_Works()
    {
        var model = new Operation
        {
            Token = "token",
            StartTime = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Status = OperationSummaryStatus.Running,
            Type = "type",
        };

        Assert.Null(model.FinishTime);
        Assert.False(model.RawData.ContainsKey("finish_time"));
        Assert.Null(model.Progress);
        Assert.False(model.RawData.ContainsKey("progress"));
        Assert.Null(model.Result);
        Assert.False(model.RawData.ContainsKey("result"));
    }

    [Fact]
    public void OptionalNonNullablePropertiesUnsetValidation_Works()
    {
        var model = new Operation
        {
            Token = "token",
            StartTime = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Status = OperationSummaryStatus.Running,
            Type = "type",
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNonNullablePropertiesSetToNullAreNotSet_Works()
    {
        var model = new Operation
        {
            Token = "token",
            StartTime = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Status = OperationSummaryStatus.Running,
            Type = "type",

            // Null should be interpreted as omitted for these properties
            FinishTime = null,
            Progress = null,
            Result = null,
        };

        Assert.Null(model.FinishTime);
        Assert.False(model.RawData.ContainsKey("finish_time"));
        Assert.Null(model.Progress);
        Assert.False(model.RawData.ContainsKey("progress"));
        Assert.Null(model.Result);
        Assert.False(model.RawData.ContainsKey("result"));
    }

    [Fact]
    public void OptionalNonNullablePropertiesSetToNullValidation_Works()
    {
        var model = new Operation
        {
            Token = "token",
            StartTime = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Status = OperationSummaryStatus.Running,
            Type = "type",

            // Null should be interpreted as omitted for these properties
            FinishTime = null,
            Progress = null,
            Result = null,
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new Operation
        {
            Token = "token",
            StartTime = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Status = OperationSummaryStatus.Running,
            Type = "type",
            FinishTime = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Progress = "progress",
            Result = new OperationResultSuccess(JsonSerializer.Deserialize<JsonElement>("{}")),
        };

        Operation copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class OperationIntersectionMember1Test : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new OperationIntersectionMember1
        {
            Result = new OperationResultSuccess(JsonSerializer.Deserialize<JsonElement>("{}")),
        };

        OperationResult expectedResult = new OperationResultSuccess(
            JsonSerializer.Deserialize<JsonElement>("{}")
        );

        Assert.Equal(expectedResult, model.Result);
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new OperationIntersectionMember1
        {
            Result = new OperationResultSuccess(JsonSerializer.Deserialize<JsonElement>("{}")),
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<OperationIntersectionMember1>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new OperationIntersectionMember1
        {
            Result = new OperationResultSuccess(JsonSerializer.Deserialize<JsonElement>("{}")),
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<OperationIntersectionMember1>(
            element,
            ModelBase.SerializerOptions
        );
        Assert.NotNull(deserialized);

        OperationResult expectedResult = new OperationResultSuccess(
            JsonSerializer.Deserialize<JsonElement>("{}")
        );

        Assert.Equal(expectedResult, deserialized.Result);
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new OperationIntersectionMember1
        {
            Result = new OperationResultSuccess(JsonSerializer.Deserialize<JsonElement>("{}")),
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNonNullablePropertiesUnsetAreNotSet_Works()
    {
        var model = new OperationIntersectionMember1 { };

        Assert.Null(model.Result);
        Assert.False(model.RawData.ContainsKey("result"));
    }

    [Fact]
    public void OptionalNonNullablePropertiesUnsetValidation_Works()
    {
        var model = new OperationIntersectionMember1 { };

        model.Validate();
    }

    [Fact]
    public void OptionalNonNullablePropertiesSetToNullAreNotSet_Works()
    {
        var model = new OperationIntersectionMember1
        {
            // Null should be interpreted as omitted for these properties
            Result = null,
        };

        Assert.Null(model.Result);
        Assert.False(model.RawData.ContainsKey("result"));
    }

    [Fact]
    public void OptionalNonNullablePropertiesSetToNullValidation_Works()
    {
        var model = new OperationIntersectionMember1
        {
            // Null should be interpreted as omitted for these properties
            Result = null,
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new OperationIntersectionMember1
        {
            Result = new OperationResultSuccess(JsonSerializer.Deserialize<JsonElement>("{}")),
        };

        OperationIntersectionMember1 copied = new(model);

        Assert.Equal(model, copied);
    }
}
