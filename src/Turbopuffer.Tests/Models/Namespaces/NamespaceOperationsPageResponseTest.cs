using System;
using System.Collections.Generic;
using System.Text.Json;
using Turbopuffer.Core;
using Turbopuffer.Models.Namespaces;

namespace Turbopuffer.Tests.Models.Namespaces;

public class NamespaceOperationsPageResponseTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new NamespaceOperationsPageResponse
        {
            NextCursor = "next_cursor",
            Operations =
            [
                new()
                {
                    Token = "token",
                    Status = OperationStatus.Running,
                    Type = "type",
                    FinishTime = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                    Progress = "progress",
                    ProgressPercent = 0,
                    Result = new OperationResultSuccess(
                        JsonSerializer.Deserialize<JsonElement>("{}")
                    ),
                    StartTime = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                },
            ],
        };

        string expectedNextCursor = "next_cursor";
        List<Operation> expectedOperations =
        [
            new()
            {
                Token = "token",
                Status = OperationStatus.Running,
                Type = "type",
                FinishTime = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                Progress = "progress",
                ProgressPercent = 0,
                Result = new OperationResultSuccess(JsonSerializer.Deserialize<JsonElement>("{}")),
                StartTime = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            },
        ];

        Assert.Equal(expectedNextCursor, model.NextCursor);
        Assert.Equal(expectedOperations.Count, model.Operations.Count);
        for (int i = 0; i < expectedOperations.Count; i++)
        {
            Assert.Equal(expectedOperations[i], model.Operations[i]);
        }
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new NamespaceOperationsPageResponse
        {
            NextCursor = "next_cursor",
            Operations =
            [
                new()
                {
                    Token = "token",
                    Status = OperationStatus.Running,
                    Type = "type",
                    FinishTime = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                    Progress = "progress",
                    ProgressPercent = 0,
                    Result = new OperationResultSuccess(
                        JsonSerializer.Deserialize<JsonElement>("{}")
                    ),
                    StartTime = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                },
            ],
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<NamespaceOperationsPageResponse>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new NamespaceOperationsPageResponse
        {
            NextCursor = "next_cursor",
            Operations =
            [
                new()
                {
                    Token = "token",
                    Status = OperationStatus.Running,
                    Type = "type",
                    FinishTime = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                    Progress = "progress",
                    ProgressPercent = 0,
                    Result = new OperationResultSuccess(
                        JsonSerializer.Deserialize<JsonElement>("{}")
                    ),
                    StartTime = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                },
            ],
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<NamespaceOperationsPageResponse>(
            element,
            ModelBase.SerializerOptions
        );
        Assert.NotNull(deserialized);

        string expectedNextCursor = "next_cursor";
        List<Operation> expectedOperations =
        [
            new()
            {
                Token = "token",
                Status = OperationStatus.Running,
                Type = "type",
                FinishTime = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                Progress = "progress",
                ProgressPercent = 0,
                Result = new OperationResultSuccess(JsonSerializer.Deserialize<JsonElement>("{}")),
                StartTime = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            },
        ];

        Assert.Equal(expectedNextCursor, deserialized.NextCursor);
        Assert.Equal(expectedOperations.Count, deserialized.Operations.Count);
        for (int i = 0; i < expectedOperations.Count; i++)
        {
            Assert.Equal(expectedOperations[i], deserialized.Operations[i]);
        }
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new NamespaceOperationsPageResponse
        {
            NextCursor = "next_cursor",
            Operations =
            [
                new()
                {
                    Token = "token",
                    Status = OperationStatus.Running,
                    Type = "type",
                    FinishTime = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                    Progress = "progress",
                    ProgressPercent = 0,
                    Result = new OperationResultSuccess(
                        JsonSerializer.Deserialize<JsonElement>("{}")
                    ),
                    StartTime = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                },
            ],
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new NamespaceOperationsPageResponse
        {
            NextCursor = "next_cursor",
            Operations =
            [
                new()
                {
                    Token = "token",
                    Status = OperationStatus.Running,
                    Type = "type",
                    FinishTime = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                    Progress = "progress",
                    ProgressPercent = 0,
                    Result = new OperationResultSuccess(
                        JsonSerializer.Deserialize<JsonElement>("{}")
                    ),
                    StartTime = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                },
            ],
        };

        NamespaceOperationsPageResponse copied = new(model);

        Assert.Equal(model, copied);
    }
}
