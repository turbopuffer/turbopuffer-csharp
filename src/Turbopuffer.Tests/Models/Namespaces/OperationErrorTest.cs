using System.Text.Json;
using Turbopuffer.Core;
using Turbopuffer.Models.Namespaces;

namespace Turbopuffer.Tests.Models.Namespaces;

public class OperationErrorTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new OperationError
        {
            Detail = new() { Error = "error", HelpUrl = "help_url" },
            StatusCode = 0,
        };

        Detail expectedDetail = new() { Error = "error", HelpUrl = "help_url" };
        long expectedStatusCode = 0;

        Assert.Equal(expectedDetail, model.Detail);
        Assert.Equal(expectedStatusCode, model.StatusCode);
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new OperationError
        {
            Detail = new() { Error = "error", HelpUrl = "help_url" },
            StatusCode = 0,
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<OperationError>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new OperationError
        {
            Detail = new() { Error = "error", HelpUrl = "help_url" },
            StatusCode = 0,
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<OperationError>(
            element,
            ModelBase.SerializerOptions
        );
        Assert.NotNull(deserialized);

        Detail expectedDetail = new() { Error = "error", HelpUrl = "help_url" };
        long expectedStatusCode = 0;

        Assert.Equal(expectedDetail, deserialized.Detail);
        Assert.Equal(expectedStatusCode, deserialized.StatusCode);
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new OperationError
        {
            Detail = new() { Error = "error", HelpUrl = "help_url" },
            StatusCode = 0,
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new OperationError
        {
            Detail = new() { Error = "error", HelpUrl = "help_url" },
            StatusCode = 0,
        };

        OperationError copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class DetailTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new Detail { Error = "error", HelpUrl = "help_url" };

        string expectedError = "error";
        JsonElement expectedStatus = JsonSerializer.SerializeToElement("error");
        string expectedHelpUrl = "help_url";

        Assert.Equal(expectedError, model.Error);
        Assert.True(JsonElement.DeepEquals(expectedStatus, model.Status));
        Assert.Equal(expectedHelpUrl, model.HelpUrl);
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new Detail { Error = "error", HelpUrl = "help_url" };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Detail>(json, ModelBase.SerializerOptions);

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new Detail { Error = "error", HelpUrl = "help_url" };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Detail>(element, ModelBase.SerializerOptions);
        Assert.NotNull(deserialized);

        string expectedError = "error";
        JsonElement expectedStatus = JsonSerializer.SerializeToElement("error");
        string expectedHelpUrl = "help_url";

        Assert.Equal(expectedError, deserialized.Error);
        Assert.True(JsonElement.DeepEquals(expectedStatus, deserialized.Status));
        Assert.Equal(expectedHelpUrl, deserialized.HelpUrl);
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new Detail { Error = "error", HelpUrl = "help_url" };

        model.Validate();
    }

    [Fact]
    public void OptionalNonNullablePropertiesUnsetAreNotSet_Works()
    {
        var model = new Detail { Error = "error" };

        Assert.Null(model.HelpUrl);
        Assert.False(model.RawData.ContainsKey("help_url"));
    }

    [Fact]
    public void OptionalNonNullablePropertiesUnsetValidation_Works()
    {
        var model = new Detail { Error = "error" };

        model.Validate();
    }

    [Fact]
    public void OptionalNonNullablePropertiesSetToNullAreNotSet_Works()
    {
        var model = new Detail
        {
            Error = "error",

            // Null should be interpreted as omitted for these properties
            HelpUrl = null,
        };

        Assert.Null(model.HelpUrl);
        Assert.False(model.RawData.ContainsKey("help_url"));
    }

    [Fact]
    public void OptionalNonNullablePropertiesSetToNullValidation_Works()
    {
        var model = new Detail
        {
            Error = "error",

            // Null should be interpreted as omitted for these properties
            HelpUrl = null,
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new Detail { Error = "error", HelpUrl = "help_url" };

        Detail copied = new(model);

        Assert.Equal(model, copied);
    }
}
