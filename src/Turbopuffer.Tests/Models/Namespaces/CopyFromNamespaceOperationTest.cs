using System;
using System.Collections.Generic;
using System.Text.Json;
using Turbopuffer.Core;
using Turbopuffer.Models.Namespaces;

namespace Turbopuffer.Tests.Models.Namespaces;

public class CopyFromNamespaceOperationTest : TestBase
{
    [Fact]
    public void RunningValidationWorks()
    {
        CopyFromNamespaceOperation value = new Running()
        {
            StartTime = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Progress = "progress",
            ProgressPercent = 0,
            ProgressStages = new Dictionary<string, long>() { { "wal", 100 }, { "index", 45 } },
        };
        value.Validate();
    }

    [Fact]
    public void FinishedValidationWorks()
    {
        CopyFromNamespaceOperation value = new Finished()
        {
            FinishTime = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Result = new Success(
                new WriteResult()
                {
                    Billing = new()
                    {
                        BillableLogicalBytesWritten = 0,
                        Query = new()
                        {
                            BillableLogicalBytesQueried = 0,
                            BillableLogicalBytesReturned = 0,
                        },
                    },
                    Message = "message",
                    RowsAffected = 0,
                    DeletedIds = ["182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e"],
                    PatchedIds = ["182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e"],
                    Performance = new()
                    {
                        ServerTotalMs = 0,
                        EmbeddingMs = 0,
                        EmbeddingTokens = 0,
                    },
                    RowsDeleted = 0,
                    RowsPatched = 0,
                    RowsRemaining = true,
                    RowsUpserted = 0,
                    UpsertedIds = ["182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e"],
                }
            ),
            StartTime = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
        };
        value.Validate();
    }

    [Fact]
    public void RunningSerializationRoundtripWorks()
    {
        CopyFromNamespaceOperation value = new Running()
        {
            StartTime = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Progress = "progress",
            ProgressPercent = 0,
            ProgressStages = new Dictionary<string, long>() { { "wal", 100 }, { "index", 45 } },
        };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<CopyFromNamespaceOperation>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void FinishedSerializationRoundtripWorks()
    {
        CopyFromNamespaceOperation value = new Finished()
        {
            FinishTime = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Result = new Success(
                new WriteResult()
                {
                    Billing = new()
                    {
                        BillableLogicalBytesWritten = 0,
                        Query = new()
                        {
                            BillableLogicalBytesQueried = 0,
                            BillableLogicalBytesReturned = 0,
                        },
                    },
                    Message = "message",
                    RowsAffected = 0,
                    DeletedIds = ["182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e"],
                    PatchedIds = ["182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e"],
                    Performance = new()
                    {
                        ServerTotalMs = 0,
                        EmbeddingMs = 0,
                        EmbeddingTokens = 0,
                    },
                    RowsDeleted = 0,
                    RowsPatched = 0,
                    RowsRemaining = true,
                    RowsUpserted = 0,
                    UpsertedIds = ["182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e"],
                }
            ),
            StartTime = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
        };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<CopyFromNamespaceOperation>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }
}

public class RunningTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new Running
        {
            StartTime = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Progress = "progress",
            ProgressPercent = 0,
            ProgressStages = new Dictionary<string, long>() { { "wal", 100 }, { "index", 45 } },
        };

        DateTimeOffset expectedStartTime = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z");
        JsonElement expectedStatus = JsonSerializer.SerializeToElement("running");
        string expectedProgress = "progress";
        long expectedProgressPercent = 0;
        Dictionary<string, long> expectedProgressStages = new() { { "wal", 100 }, { "index", 45 } };

        Assert.Equal(expectedStartTime, model.StartTime);
        Assert.True(JsonElement.DeepEquals(expectedStatus, model.Status));
        Assert.Equal(expectedProgress, model.Progress);
        Assert.Equal(expectedProgressPercent, model.ProgressPercent);
        Assert.NotNull(model.ProgressStages);
        Assert.Equal(expectedProgressStages.Count, model.ProgressStages.Count);
        foreach (var item in expectedProgressStages)
        {
            Assert.True(model.ProgressStages.TryGetValue(item.Key, out var value));

            Assert.Equal(value, model.ProgressStages[item.Key]);
        }
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new Running
        {
            StartTime = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Progress = "progress",
            ProgressPercent = 0,
            ProgressStages = new Dictionary<string, long>() { { "wal", 100 }, { "index", 45 } },
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Running>(json, ModelBase.SerializerOptions);

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new Running
        {
            StartTime = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Progress = "progress",
            ProgressPercent = 0,
            ProgressStages = new Dictionary<string, long>() { { "wal", 100 }, { "index", 45 } },
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Running>(
            element,
            ModelBase.SerializerOptions
        );
        Assert.NotNull(deserialized);

        DateTimeOffset expectedStartTime = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z");
        JsonElement expectedStatus = JsonSerializer.SerializeToElement("running");
        string expectedProgress = "progress";
        long expectedProgressPercent = 0;
        Dictionary<string, long> expectedProgressStages = new() { { "wal", 100 }, { "index", 45 } };

        Assert.Equal(expectedStartTime, deserialized.StartTime);
        Assert.True(JsonElement.DeepEquals(expectedStatus, deserialized.Status));
        Assert.Equal(expectedProgress, deserialized.Progress);
        Assert.Equal(expectedProgressPercent, deserialized.ProgressPercent);
        Assert.NotNull(deserialized.ProgressStages);
        Assert.Equal(expectedProgressStages.Count, deserialized.ProgressStages.Count);
        foreach (var item in expectedProgressStages)
        {
            Assert.True(deserialized.ProgressStages.TryGetValue(item.Key, out var value));

            Assert.Equal(value, deserialized.ProgressStages[item.Key]);
        }
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new Running
        {
            StartTime = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Progress = "progress",
            ProgressPercent = 0,
            ProgressStages = new Dictionary<string, long>() { { "wal", 100 }, { "index", 45 } },
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNonNullablePropertiesUnsetAreNotSet_Works()
    {
        var model = new Running { StartTime = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z") };

        Assert.Null(model.Progress);
        Assert.False(model.RawData.ContainsKey("progress"));
        Assert.Null(model.ProgressPercent);
        Assert.False(model.RawData.ContainsKey("progress_percent"));
        Assert.Null(model.ProgressStages);
        Assert.False(model.RawData.ContainsKey("progress_stages"));
    }

    [Fact]
    public void OptionalNonNullablePropertiesUnsetValidation_Works()
    {
        var model = new Running { StartTime = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z") };

        model.Validate();
    }

    [Fact]
    public void OptionalNonNullablePropertiesSetToNullAreNotSet_Works()
    {
        var model = new Running
        {
            StartTime = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),

            // Null should be interpreted as omitted for these properties
            Progress = null,
            ProgressPercent = null,
            ProgressStages = null,
        };

        Assert.Null(model.Progress);
        Assert.False(model.RawData.ContainsKey("progress"));
        Assert.Null(model.ProgressPercent);
        Assert.False(model.RawData.ContainsKey("progress_percent"));
        Assert.Null(model.ProgressStages);
        Assert.False(model.RawData.ContainsKey("progress_stages"));
    }

    [Fact]
    public void OptionalNonNullablePropertiesSetToNullValidation_Works()
    {
        var model = new Running
        {
            StartTime = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),

            // Null should be interpreted as omitted for these properties
            Progress = null,
            ProgressPercent = null,
            ProgressStages = null,
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new Running
        {
            StartTime = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Progress = "progress",
            ProgressPercent = 0,
            ProgressStages = new Dictionary<string, long>() { { "wal", 100 }, { "index", 45 } },
        };

        Running copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class FinishedTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new Finished
        {
            FinishTime = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Result = new Success(
                new WriteResult()
                {
                    Billing = new()
                    {
                        BillableLogicalBytesWritten = 0,
                        Query = new()
                        {
                            BillableLogicalBytesQueried = 0,
                            BillableLogicalBytesReturned = 0,
                        },
                    },
                    Message = "message",
                    RowsAffected = 0,
                    DeletedIds = ["182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e"],
                    PatchedIds = ["182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e"],
                    Performance = new()
                    {
                        ServerTotalMs = 0,
                        EmbeddingMs = 0,
                        EmbeddingTokens = 0,
                    },
                    RowsDeleted = 0,
                    RowsPatched = 0,
                    RowsRemaining = true,
                    RowsUpserted = 0,
                    UpsertedIds = ["182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e"],
                }
            ),
            StartTime = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
        };

        DateTimeOffset expectedFinishTime = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z");
        CopyFromNamespaceOperationResult expectedResult = new Success(
            new WriteResult()
            {
                Billing = new()
                {
                    BillableLogicalBytesWritten = 0,
                    Query = new()
                    {
                        BillableLogicalBytesQueried = 0,
                        BillableLogicalBytesReturned = 0,
                    },
                },
                Message = "message",
                RowsAffected = 0,
                DeletedIds = ["182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e"],
                PatchedIds = ["182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e"],
                Performance = new()
                {
                    ServerTotalMs = 0,
                    EmbeddingMs = 0,
                    EmbeddingTokens = 0,
                },
                RowsDeleted = 0,
                RowsPatched = 0,
                RowsRemaining = true,
                RowsUpserted = 0,
                UpsertedIds = ["182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e"],
            }
        );
        DateTimeOffset expectedStartTime = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z");
        JsonElement expectedStatus = JsonSerializer.SerializeToElement("finished");

        Assert.Equal(expectedFinishTime, model.FinishTime);
        Assert.Equal(expectedResult, model.Result);
        Assert.Equal(expectedStartTime, model.StartTime);
        Assert.True(JsonElement.DeepEquals(expectedStatus, model.Status));
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new Finished
        {
            FinishTime = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Result = new Success(
                new WriteResult()
                {
                    Billing = new()
                    {
                        BillableLogicalBytesWritten = 0,
                        Query = new()
                        {
                            BillableLogicalBytesQueried = 0,
                            BillableLogicalBytesReturned = 0,
                        },
                    },
                    Message = "message",
                    RowsAffected = 0,
                    DeletedIds = ["182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e"],
                    PatchedIds = ["182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e"],
                    Performance = new()
                    {
                        ServerTotalMs = 0,
                        EmbeddingMs = 0,
                        EmbeddingTokens = 0,
                    },
                    RowsDeleted = 0,
                    RowsPatched = 0,
                    RowsRemaining = true,
                    RowsUpserted = 0,
                    UpsertedIds = ["182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e"],
                }
            ),
            StartTime = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Finished>(json, ModelBase.SerializerOptions);

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new Finished
        {
            FinishTime = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Result = new Success(
                new WriteResult()
                {
                    Billing = new()
                    {
                        BillableLogicalBytesWritten = 0,
                        Query = new()
                        {
                            BillableLogicalBytesQueried = 0,
                            BillableLogicalBytesReturned = 0,
                        },
                    },
                    Message = "message",
                    RowsAffected = 0,
                    DeletedIds = ["182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e"],
                    PatchedIds = ["182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e"],
                    Performance = new()
                    {
                        ServerTotalMs = 0,
                        EmbeddingMs = 0,
                        EmbeddingTokens = 0,
                    },
                    RowsDeleted = 0,
                    RowsPatched = 0,
                    RowsRemaining = true,
                    RowsUpserted = 0,
                    UpsertedIds = ["182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e"],
                }
            ),
            StartTime = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Finished>(
            element,
            ModelBase.SerializerOptions
        );
        Assert.NotNull(deserialized);

        DateTimeOffset expectedFinishTime = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z");
        CopyFromNamespaceOperationResult expectedResult = new Success(
            new WriteResult()
            {
                Billing = new()
                {
                    BillableLogicalBytesWritten = 0,
                    Query = new()
                    {
                        BillableLogicalBytesQueried = 0,
                        BillableLogicalBytesReturned = 0,
                    },
                },
                Message = "message",
                RowsAffected = 0,
                DeletedIds = ["182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e"],
                PatchedIds = ["182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e"],
                Performance = new()
                {
                    ServerTotalMs = 0,
                    EmbeddingMs = 0,
                    EmbeddingTokens = 0,
                },
                RowsDeleted = 0,
                RowsPatched = 0,
                RowsRemaining = true,
                RowsUpserted = 0,
                UpsertedIds = ["182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e"],
            }
        );
        DateTimeOffset expectedStartTime = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z");
        JsonElement expectedStatus = JsonSerializer.SerializeToElement("finished");

        Assert.Equal(expectedFinishTime, deserialized.FinishTime);
        Assert.Equal(expectedResult, deserialized.Result);
        Assert.Equal(expectedStartTime, deserialized.StartTime);
        Assert.True(JsonElement.DeepEquals(expectedStatus, deserialized.Status));
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new Finished
        {
            FinishTime = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Result = new Success(
                new WriteResult()
                {
                    Billing = new()
                    {
                        BillableLogicalBytesWritten = 0,
                        Query = new()
                        {
                            BillableLogicalBytesQueried = 0,
                            BillableLogicalBytesReturned = 0,
                        },
                    },
                    Message = "message",
                    RowsAffected = 0,
                    DeletedIds = ["182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e"],
                    PatchedIds = ["182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e"],
                    Performance = new()
                    {
                        ServerTotalMs = 0,
                        EmbeddingMs = 0,
                        EmbeddingTokens = 0,
                    },
                    RowsDeleted = 0,
                    RowsPatched = 0,
                    RowsRemaining = true,
                    RowsUpserted = 0,
                    UpsertedIds = ["182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e"],
                }
            ),
            StartTime = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new Finished
        {
            FinishTime = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Result = new Success(
                new WriteResult()
                {
                    Billing = new()
                    {
                        BillableLogicalBytesWritten = 0,
                        Query = new()
                        {
                            BillableLogicalBytesQueried = 0,
                            BillableLogicalBytesReturned = 0,
                        },
                    },
                    Message = "message",
                    RowsAffected = 0,
                    DeletedIds = ["182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e"],
                    PatchedIds = ["182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e"],
                    Performance = new()
                    {
                        ServerTotalMs = 0,
                        EmbeddingMs = 0,
                        EmbeddingTokens = 0,
                    },
                    RowsDeleted = 0,
                    RowsPatched = 0,
                    RowsRemaining = true,
                    RowsUpserted = 0,
                    UpsertedIds = ["182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e"],
                }
            ),
            StartTime = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
        };

        Finished copied = new(model);

        Assert.Equal(model, copied);
    }
}
