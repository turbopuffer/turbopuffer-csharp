using System;
using System.Collections.Frozen;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Turbopuffer.Core;

namespace Turbopuffer.Models.Namespaces;

/// <summary>
/// The current status of an asynchronous operation and its result once finished.
/// </summary>
[JsonConverter(typeof(JsonModelConverter<Operation, OperationFromRaw>))]
public sealed record class Operation : JsonModel
{
    /// <summary>
    /// The token to use when polling the operation.
    /// </summary>
    public required string Token
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<string>("token");
        }
        init { this._rawData.Set("token", value); }
    }

    /// <summary>
    /// The time at which the operation started.
    /// </summary>
    public required DateTimeOffset StartTime
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<DateTimeOffset>("start_time");
        }
        init { this._rawData.Set("start_time", value); }
    }

    /// <summary>
    /// The last recorded status. Finished operations may have succeeded or failed.
    /// </summary>
    public required ApiEnum<string, OperationSummaryStatus> Status
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<ApiEnum<string, OperationSummaryStatus>>("status");
        }
        init { this._rawData.Set("status", value); }
    }

    /// <summary>
    /// The kind of operation, such as copy_from_namespace or recall.
    /// </summary>
    public required string Type
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<string>("type");
        }
        init { this._rawData.Set("type", value); }
    }

    /// <summary>
    /// The time at which the operation finished. Only present for finished operations.
    /// </summary>
    public DateTimeOffset? FinishTime
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<DateTimeOffset>("finish_time");
        }
        init
        {
            if (value == null)
            {
                return;
            }

            this._rawData.Set("finish_time", value);
        }
    }

    /// <summary>
    /// A freeform description of the operation's progress. Only running operations
    /// may include this field, and its format may change.
    /// </summary>
    public string? Progress
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("progress");
        }
        init
        {
            if (value == null)
            {
                return;
            }

            this._rawData.Set("progress", value);
        }
    }

    /// <summary>
    /// The result of a finished asynchronous operation.
    /// </summary>
    public OperationResult? Result
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<OperationResult>("result");
        }
        init
        {
            if (value == null)
            {
                return;
            }

            this._rawData.Set("result", value);
        }
    }

    public static implicit operator OperationSummary(Operation operation) =>
        new()
        {
            Token = operation.Token,
            StartTime = operation.StartTime,
            Status = operation.Status,
            Type = operation.Type,
            FinishTime = operation.FinishTime,
            Progress = operation.Progress,
        };

    /// <inheritdoc/>
    public override void Validate()
    {
        _ = this.Token;
        _ = this.StartTime;
        this.Status.Validate();
        _ = this.Type;
        _ = this.FinishTime;
        _ = this.Progress;
        this.Result?.Validate();
    }

    public Operation() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public Operation(Operation operation)
        : base(operation) { }
#pragma warning restore CS8618

    public Operation(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    Operation(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="OperationFromRaw.FromRawUnchecked"/>
    public static Operation FromRawUnchecked(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class OperationFromRaw : IFromRawJson<Operation>
{
    /// <inheritdoc/>
    public Operation FromRawUnchecked(IReadOnlyDictionary<string, JsonElement> rawData) =>
        Operation.FromRawUnchecked(rawData);
}

[JsonConverter(
    typeof(JsonModelConverter<OperationIntersectionMember1, OperationIntersectionMember1FromRaw>)
)]
public sealed record class OperationIntersectionMember1 : JsonModel
{
    /// <summary>
    /// The result of the operation. Present only when the status is finished.
    /// </summary>
    public OperationResult? Result
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<OperationResult>("result");
        }
        init
        {
            if (value == null)
            {
                return;
            }

            this._rawData.Set("result", value);
        }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        this.Result?.Validate();
    }

    public OperationIntersectionMember1() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public OperationIntersectionMember1(OperationIntersectionMember1 operationIntersectionMember1)
        : base(operationIntersectionMember1) { }
#pragma warning restore CS8618

    public OperationIntersectionMember1(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    OperationIntersectionMember1(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="OperationIntersectionMember1FromRaw.FromRawUnchecked"/>
    public static OperationIntersectionMember1 FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class OperationIntersectionMember1FromRaw : IFromRawJson<OperationIntersectionMember1>
{
    /// <inheritdoc/>
    public OperationIntersectionMember1 FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => OperationIntersectionMember1.FromRawUnchecked(rawData);
}
