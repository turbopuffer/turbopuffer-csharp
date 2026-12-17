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
/// A summary of an asynchronous operation in a namespace.
/// </summary>
[JsonConverter(typeof(JsonModelConverter<OperationSummary, OperationSummaryFromRaw>))]
public sealed record class OperationSummary : JsonModel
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

    /// <inheritdoc/>
    public override void Validate()
    {
        _ = this.Token;
        _ = this.StartTime;
        this.Status.Validate();
        _ = this.Type;
        _ = this.FinishTime;
        _ = this.Progress;
    }

    public OperationSummary() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public OperationSummary(OperationSummary operationSummary)
        : base(operationSummary) { }
#pragma warning restore CS8618

    public OperationSummary(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    OperationSummary(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="OperationSummaryFromRaw.FromRawUnchecked"/>
    public static OperationSummary FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class OperationSummaryFromRaw : IFromRawJson<OperationSummary>
{
    /// <inheritdoc/>
    public OperationSummary FromRawUnchecked(IReadOnlyDictionary<string, JsonElement> rawData) =>
        OperationSummary.FromRawUnchecked(rawData);
}

/// <summary>
/// The last recorded status. Finished operations may have succeeded or failed.
/// </summary>
[JsonConverter(typeof(OperationSummaryStatusConverter))]
public enum OperationSummaryStatus
{
    Running,
    Finished,
}

sealed class OperationSummaryStatusConverter : JsonConverter<OperationSummaryStatus>
{
    public override OperationSummaryStatus Read(
        ref Utf8JsonReader reader,
        Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "running" => OperationSummaryStatus.Running,
            "finished" => OperationSummaryStatus.Finished,
            _ => (OperationSummaryStatus)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        OperationSummaryStatus value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                OperationSummaryStatus.Running => "running",
                OperationSummaryStatus.Finished => "finished",
                _ => throw new TurbopufferInvalidDataException(
                    string.Format("Invalid value '{0}' in {1}", value, nameof(value))
                ),
            },
            options
        );
    }
}
