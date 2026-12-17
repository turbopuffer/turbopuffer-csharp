using System;
using System.Text.Json;
using Turbopuffer.Core;
using Turbopuffer.Exceptions;
using Turbopuffer.Models.Namespaces;

namespace Turbopuffer.Tests.Models.Namespaces;

public class OperationSummaryTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new OperationSummary
        {
            Token = "token",
            StartTime = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Status = OperationSummaryStatus.Running,
            Type = "type",
            FinishTime = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Progress = "progress",
        };

        string expectedToken = "token";
        DateTimeOffset expectedStartTime = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z");
        ApiEnum<string, OperationSummaryStatus> expectedStatus = OperationSummaryStatus.Running;
        string expectedType = "type";
        DateTimeOffset expectedFinishTime = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z");
        string expectedProgress = "progress";

        Assert.Equal(expectedToken, model.Token);
        Assert.Equal(expectedStartTime, model.StartTime);
        Assert.Equal(expectedStatus, model.Status);
        Assert.Equal(expectedType, model.Type);
        Assert.Equal(expectedFinishTime, model.FinishTime);
        Assert.Equal(expectedProgress, model.Progress);
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new OperationSummary
        {
            Token = "token",
            StartTime = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Status = OperationSummaryStatus.Running,
            Type = "type",
            FinishTime = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Progress = "progress",
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<OperationSummary>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new OperationSummary
        {
            Token = "token",
            StartTime = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Status = OperationSummaryStatus.Running,
            Type = "type",
            FinishTime = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Progress = "progress",
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<OperationSummary>(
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

        Assert.Equal(expectedToken, deserialized.Token);
        Assert.Equal(expectedStartTime, deserialized.StartTime);
        Assert.Equal(expectedStatus, deserialized.Status);
        Assert.Equal(expectedType, deserialized.Type);
        Assert.Equal(expectedFinishTime, deserialized.FinishTime);
        Assert.Equal(expectedProgress, deserialized.Progress);
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new OperationSummary
        {
            Token = "token",
            StartTime = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Status = OperationSummaryStatus.Running,
            Type = "type",
            FinishTime = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Progress = "progress",
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNonNullablePropertiesUnsetAreNotSet_Works()
    {
        var model = new OperationSummary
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
    }

    [Fact]
    public void OptionalNonNullablePropertiesUnsetValidation_Works()
    {
        var model = new OperationSummary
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
        var model = new OperationSummary
        {
            Token = "token",
            StartTime = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Status = OperationSummaryStatus.Running,
            Type = "type",

            // Null should be interpreted as omitted for these properties
            FinishTime = null,
            Progress = null,
        };

        Assert.Null(model.FinishTime);
        Assert.False(model.RawData.ContainsKey("finish_time"));
        Assert.Null(model.Progress);
        Assert.False(model.RawData.ContainsKey("progress"));
    }

    [Fact]
    public void OptionalNonNullablePropertiesSetToNullValidation_Works()
    {
        var model = new OperationSummary
        {
            Token = "token",
            StartTime = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Status = OperationSummaryStatus.Running,
            Type = "type",

            // Null should be interpreted as omitted for these properties
            FinishTime = null,
            Progress = null,
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new OperationSummary
        {
            Token = "token",
            StartTime = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Status = OperationSummaryStatus.Running,
            Type = "type",
            FinishTime = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Progress = "progress",
        };

        OperationSummary copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class OperationSummaryStatusTest : TestBase
{
    [Theory]
    [InlineData(OperationSummaryStatus.Running)]
    [InlineData(OperationSummaryStatus.Finished)]
    public void Validation_Works(OperationSummaryStatus rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, OperationSummaryStatus> value = rawValue;
        value.Validate();
    }

    [Fact]
    public void InvalidEnumValidationThrows_Works()
    {
        var value = JsonSerializer.Deserialize<ApiEnum<string, OperationSummaryStatus>>(
            JsonSerializer.SerializeToElement("invalid value"),
            ModelBase.SerializerOptions
        );

        Assert.NotNull(value);
        Assert.Throws<TurbopufferInvalidDataException>(() => value.Validate());
    }

    [Theory]
    [InlineData(OperationSummaryStatus.Running)]
    [InlineData(OperationSummaryStatus.Finished)]
    public void SerializationRoundtrip_Works(OperationSummaryStatus rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, OperationSummaryStatus> value = rawValue;

        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ApiEnum<string, OperationSummaryStatus>>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void InvalidEnumSerializationRoundtrip_Works()
    {
        var value = JsonSerializer.Deserialize<ApiEnum<string, OperationSummaryStatus>>(
            JsonSerializer.SerializeToElement("invalid value"),
            ModelBase.SerializerOptions
        );
        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ApiEnum<string, OperationSummaryStatus>>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }
}
