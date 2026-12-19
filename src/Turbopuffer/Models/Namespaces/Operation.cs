using System;
using System.Collections.Frozen;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Turbopuffer.Core;
using Turbopuffer.Exceptions;

namespace Turbopuffer.Models.Namespaces;

/// <summary>
/// The current status of an asynchronous operation in a namespace.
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
    /// The last recorded status. Finished operations may have succeeded or failed.
    /// </summary>
    public required ApiEnum<string, OperationStatus> Status
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<ApiEnum<string, OperationStatus>>("status");
        }
        init { this._rawData.Set("status", value); }
    }

    /// <summary>
    /// The kind of operation, such as copy_from_namespace or recall. New types may
    /// be added in the future.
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
    /// An estimate of the percentage of work completed, from 0 to 100. Only some
    /// running operations report this field. Check `status` to determine whether
    /// the operation has finished.
    /// </summary>
    public double? ProgressPercent
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<double>("progress_percent");
        }
        init
        {
            if (value == null)
            {
                return;
            }

            this._rawData.Set("progress_percent", value);
        }
    }

    /// <summary>
    /// The result of the operation. Only included when polling a finished operation
    /// by token.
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

    /// <summary>
    /// The time at which the operation started.
    /// </summary>
    public DateTimeOffset? StartTime
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<DateTimeOffset>("start_time");
        }
        init
        {
            if (value == null)
            {
                return;
            }

            this._rawData.Set("start_time", value);
        }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        _ = this.Token;
        this.Status.Validate();
        _ = this.Type;
        _ = this.FinishTime;
        _ = this.Progress;
        _ = this.ProgressPercent;
        this.Result?.Validate();
        _ = this.StartTime;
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

/// <summary>
/// The last recorded status. Finished operations may have succeeded or failed.
/// </summary>
[JsonConverter(typeof(OperationStatusConverter))]
public enum OperationStatus
{
    Running,
    Finished,
}

sealed class OperationStatusConverter : JsonConverter<OperationStatus>
{
    public override OperationStatus Read(
        ref Utf8JsonReader reader,
        Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "running" => OperationStatus.Running,
            "finished" => OperationStatus.Finished,
            _ => (OperationStatus)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        OperationStatus value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                OperationStatus.Running => "running",
                OperationStatus.Finished => "finished",
                _ => throw new TurbopufferInvalidDataException(
                    string.Format("Invalid value '{0}' in {1}", value, nameof(value))
                ),
            },
            options
        );
    }
}
