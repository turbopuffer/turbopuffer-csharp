using System.Text.Json;
using Turbopuffer.Core;
using Turbopuffer.Models.Namespaces;

namespace Turbopuffer.Tests.Models.Namespaces;

public class OperationResultTest : TestBase
{
    [Fact]
    public void SuccessValidationWorks()
    {
        OperationResult value = new OperationResultSuccess(
            JsonSerializer.Deserialize<JsonElement>("{}")
        );
        value.Validate();
    }

    [Fact]
    public void ErrorValidationWorks()
    {
        OperationResult value = new OperationResultError(
            new OperationError()
            {
                Detail = new() { Error = "error", HelpUrl = "help_url" },
                StatusCode = 0,
            }
        );
        value.Validate();
    }

    [Fact]
    public void SuccessSerializationRoundtripWorks()
    {
        OperationResult value = new OperationResultSuccess(
            JsonSerializer.Deserialize<JsonElement>("{}")
        );
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<OperationResult>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void ErrorSerializationRoundtripWorks()
    {
        OperationResult value = new OperationResultError(
            new OperationError()
            {
                Detail = new() { Error = "error", HelpUrl = "help_url" },
                StatusCode = 0,
            }
        );
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<OperationResult>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }
}

public class OperationResultSuccessTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new OperationResultSuccess
        {
            Success = JsonSerializer.Deserialize<JsonElement>("{}"),
        };

        JsonElement expectedSuccess = JsonSerializer.Deserialize<JsonElement>("{}");

        Assert.True(JsonElement.DeepEquals(expectedSuccess, model.Success));
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new OperationResultSuccess
        {
            Success = JsonSerializer.Deserialize<JsonElement>("{}"),
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<OperationResultSuccess>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new OperationResultSuccess
        {
            Success = JsonSerializer.Deserialize<JsonElement>("{}"),
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<OperationResultSuccess>(
            element,
            ModelBase.SerializerOptions
        );
        Assert.NotNull(deserialized);

        JsonElement expectedSuccess = JsonSerializer.Deserialize<JsonElement>("{}");

        Assert.True(JsonElement.DeepEquals(expectedSuccess, deserialized.Success));
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new OperationResultSuccess
        {
            Success = JsonSerializer.Deserialize<JsonElement>("{}"),
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new OperationResultSuccess
        {
            Success = JsonSerializer.Deserialize<JsonElement>("{}"),
        };

        OperationResultSuccess copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class OperationResultErrorTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new OperationResultError
        {
            Error = new()
            {
                Detail = new() { Error = "error", HelpUrl = "help_url" },
                StatusCode = 0,
            },
        };

        OperationError expectedError = new()
        {
            Detail = new() { Error = "error", HelpUrl = "help_url" },
            StatusCode = 0,
        };

        Assert.Equal(expectedError, model.Error);
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new OperationResultError
        {
            Error = new()
            {
                Detail = new() { Error = "error", HelpUrl = "help_url" },
                StatusCode = 0,
            },
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<OperationResultError>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new OperationResultError
        {
            Error = new()
            {
                Detail = new() { Error = "error", HelpUrl = "help_url" },
                StatusCode = 0,
            },
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<OperationResultError>(
            element,
            ModelBase.SerializerOptions
        );
        Assert.NotNull(deserialized);

        OperationError expectedError = new()
        {
            Detail = new() { Error = "error", HelpUrl = "help_url" },
            StatusCode = 0,
        };

        Assert.Equal(expectedError, deserialized.Error);
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new OperationResultError
        {
            Error = new()
            {
                Detail = new() { Error = "error", HelpUrl = "help_url" },
                StatusCode = 0,
            },
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new OperationResultError
        {
            Error = new()
            {
                Detail = new() { Error = "error", HelpUrl = "help_url" },
                StatusCode = 0,
            },
        };

        OperationResultError copied = new(model);

        Assert.Equal(model, copied);
    }
}
