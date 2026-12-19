using System.Text.Json;
using Turbopuffer.Core;
using Turbopuffer.Exceptions;
using Turbopuffer.Models.Namespaces;

namespace Turbopuffer.Tests.Models.Namespaces;

public class CopyFromNamespaceCancellationTest : TestBase
{
    [Fact]
    public void AcceptedValidationWorks()
    {
        CopyFromNamespaceCancellation value = new Accepted("token");
        value.Validate();
    }

    [Fact]
    public void FinishedValidationWorks()
    {
        CopyFromNamespaceCancellation value = new Finished();
        value.Validate();
    }

    [Fact]
    public void AcceptedSerializationRoundtripWorks()
    {
        CopyFromNamespaceCancellation value = new Accepted("token");
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<CopyFromNamespaceCancellation>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void FinishedSerializationRoundtripWorks()
    {
        CopyFromNamespaceCancellation value = new Finished();
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<CopyFromNamespaceCancellation>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }
}

public class AcceptedTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new Accepted { Token = "token" };

        string expectedToken = "token";

        Assert.Equal(expectedToken, model.Token);
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new Accepted { Token = "token" };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Accepted>(json, ModelBase.SerializerOptions);

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new Accepted { Token = "token" };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Accepted>(
            element,
            ModelBase.SerializerOptions
        );
        Assert.NotNull(deserialized);

        string expectedToken = "token";

        Assert.Equal(expectedToken, deserialized.Token);
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new Accepted { Token = "token" };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new Accepted { Token = "token" };

        Accepted copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class FinishedTest : TestBase
{
    [Fact]
    public void DefaultValidation_Works()
    {
        var constant = new Finished();
        constant.Validate();
    }

    [Fact]
    public void ValidConstantValidation_Works()
    {
        var constant = JsonSerializer.Deserialize<Finished>(
            JsonSerializer.Deserialize<JsonElement>(
                """
                {
                  "status": "OK"
                }
                """
            ),
            ModelBase.SerializerOptions
        );

        Assert.NotNull(constant);
        constant.Validate();
    }

    [Fact]
    public void InvalidConstantValidationThrows_Works()
    {
        var constant = JsonSerializer.Deserialize<Finished>(
            JsonSerializer.SerializeToElement("invalid value"),
            ModelBase.SerializerOptions
        );

        Assert.NotNull(constant);
        Assert.Throws<TurbopufferInvalidDataException>(() => constant.Validate());
    }

    [Fact]
    public void DefaultRoundtrip_Works()
    {
        var constant = new Finished();
        string element = JsonSerializer.Serialize(constant, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Finished>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(constant, deserialized);
    }

    [Fact]
    public void ValidConstantRoundtrip_Works()
    {
        var constant = JsonSerializer.Deserialize<Finished>(
            JsonSerializer.Deserialize<JsonElement>(
                """
                {
                  "status": "OK"
                }
                """
            ),
            ModelBase.SerializerOptions
        );
        string element = JsonSerializer.Serialize(constant, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Finished>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(constant, deserialized);
    }

    [Fact]
    public void InvalidConstantRoundtrip_Works()
    {
        var constant = JsonSerializer.Deserialize<Finished>(
            JsonSerializer.SerializeToElement("invalid value"),
            ModelBase.SerializerOptions
        );
        string element = JsonSerializer.Serialize(constant, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Finished>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(constant, deserialized);
    }
}
