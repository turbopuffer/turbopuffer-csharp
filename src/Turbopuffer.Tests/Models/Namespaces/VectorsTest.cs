using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Threading.Tasks;
using Turbopuffer.Core;
using Turbopuffer.Exceptions;
using Turbopuffer.Models.Namespaces;

namespace Turbopuffer.Tests.Models.Namespaces;

public class VectorsTest : TestBase
{
    static JsonElement Json(string json) => JsonSerializer.Deserialize<JsonElement>(json);

    public static TheoryData<float[], string> KnownValues =>
        new()
        {
            { [0.5f, -1.25f, 3.0f], "AAAAPwAAoL8AAEBA" },
            { [1.0f], "AACAPw==" },
            { [1.0f, 2.0f], "AACAPwAAAEA=" },
            { [0.1f, 0.2f, 0.3f], "zczMPc3MTD6amZk+" },
            { [], "" },
        };

    [Theory]
    [MemberData(nameof(KnownValues))]
    public void Encode_KnownValues(float[] vector, string expected)
    {
        Assert.Equal(expected, Vectors.Encode(vector));
        Assert.Equal(vector, Vectors.Decode(expected));
        Assert.Equal(vector, Vectors.Decode(expected, VectorDType.F32));
    }

    [Fact]
    public void F32_Roundtrips()
    {
        float[] vector =
        [
            0f,
            -0f,
            1f,
            -1f,
            float.Epsilon,
            float.MinValue,
            float.MaxValue,
            float.PositiveInfinity,
            float.NegativeInfinity,
            float.NaN,
            3.14159265f,
            1e-30f,
        ];

        var decoded = Vectors.Decode(Vectors.Encode(vector));

        Assert.Equal(vector.Length, decoded.Length);
        for (var i = 0; i < vector.Length; i++)
        {
            // Compare bits so -0 and NaN are checked exactly.
            Assert.Equal(
                BitConverter.ToInt32(BitConverter.GetBytes(vector[i]), 0),
                BitConverter.ToInt32(BitConverter.GetBytes(decoded[i]), 0)
            );
        }
    }

    [Fact]
    public void F16_DecodesKnownValues()
    {
        // Little-endian IEEE 754 half-precision bit patterns.
        ushort[] halves = [0x3C00, 0xC000, 0x3800, 0x7BFF, 0x0001, 0x0000, 0x8000, 0x7C00, 0xFC00];
        float[] expected =
        [
            1f,
            -2f,
            0.5f,
            65504f,
            5.9604645e-8f, // smallest subnormal, 2^-24
            0f,
            -0f,
            float.PositiveInfinity,
            float.NegativeInfinity,
        ];
        var bytes = new byte[halves.Length * 2];
        for (var i = 0; i < halves.Length; i++)
        {
            bytes[2 * i] = (byte)(halves[i] & 0xFF);
            bytes[2 * i + 1] = (byte)(halves[i] >> 8);
        }

        var decoded = Vectors.Decode(Convert.ToBase64String(bytes), VectorDType.F16);

        Assert.Equal(expected, decoded);
        Assert.Equal(
            unchecked((int)0x80000000),
            BitConverter.ToInt32(BitConverter.GetBytes(decoded[6]), 0)
        );
        Assert.True(
            float.IsNaN(Vectors.Decode(Convert.ToBase64String([0x01, 0x7C]), VectorDType.F16)[0])
        );
    }

#if NET
    // Half is unavailable on .NET Framework, where the manual conversion is covered by
    // F16_DecodesKnownValues.
    [Fact]
    public void F16_Roundtrips()
    {
        // Every finite half, encoded and decoded, matches the BCL's conversion.
        var bytes = new byte[2 * 0x7C00];
        for (var bits = 0; bits < 0x7C00; bits++)
        {
            bytes[2 * bits] = (byte)(bits & 0xFF);
            bytes[2 * bits + 1] = (byte)(bits >> 8);
        }

        var decoded = Vectors.Decode(Convert.ToBase64String(bytes), VectorDType.F16);

        Assert.Equal(0x7C00, decoded.Length);
        for (var bits = 0; bits < 0x7C00; bits++)
        {
            Assert.Equal((float)BitConverter.Int16BitsToHalf((short)bits), decoded[bits]);
        }
    }
#endif

    [Fact]
    public void I8_Roundtrips()
    {
        var bytes = new byte[256];
        for (var i = 0; i < 256; i++)
        {
            bytes[i] = (byte)i;
        }

        var decoded = Vectors.Decode(Convert.ToBase64String(bytes), VectorDType.I8);

        Assert.Equal(256, decoded.Length);
        Assert.Equal(0f, decoded[0]);
        Assert.Equal(127f, decoded[0x7F]);
        Assert.Equal(-128f, decoded[0x80]);
        Assert.Equal(-1f, decoded[0xFF]);
        for (var i = 0; i < 256; i++)
        {
            Assert.Equal((sbyte)i, decoded[i]);
        }
    }

    [Theory]
    [InlineData("AACAPw", VectorDType.F32)] // unpadded
    [InlineData("AACA", VectorDType.F32)] // 3 bytes
    [InlineData("AACA", VectorDType.F16)] // 3 bytes
    [InlineData("not base64!", VectorDType.I8)]
    public void Decode_RejectsInvalid(string base64, VectorDType dtype)
    {
        Assert.Throws<FormatException>(() => Vectors.Decode(base64, dtype));
    }

    [Fact]
    public void DecodeJson_AcceptsStringOrArray()
    {
        Assert.Equal([0.5f, -1.25f, 3.0f], Vectors.Decode(Json("\"AAAAPwAAoL8AAEBA\"")));
        Assert.Equal([0.5f, -1.25f, 3.0f], Vectors.Decode(Json("[0.5, -1.25, 3]")));
        // dtype only applies to base64.
        Assert.Equal([1f, 2f], Vectors.Decode(Json("[1, 2]"), VectorDType.I8));
        Assert.Equal([1f, 2f], Vectors.Decode(Json("\"AQI=\""), VectorDType.I8));

        Assert.Throws<FormatException>(() => Vectors.Decode(Json("null")));
        Assert.Throws<FormatException>(() => Vectors.Decode(Json("[1, \"a\"]")));
        Assert.Throws<FormatException>(() => Vectors.Decode(Json("{}")));
    }

    [Fact]
    public void Row_SetVector_StoresBase64()
    {
        var row = new Row().Set("id", 1).SetVector([0.5f, -1.25f, 3.0f]).SetVector("other", [1f]);

        Assert.Equal("AAAAPwAAoL8AAEBA", row.Get<string>("vector"));
        Assert.Equal("AACAPw==", row.Get<string>("other"));
        Assert.Equal([0.5f, -1.25f, 3.0f], row.GetVector());
        Assert.Equal([1f], row.GetVector("other"));
    }

    [Fact]
    public void Row_GetVector_DecodesResponseFormats()
    {
        var row = JsonSerializer.Deserialize<Row>(
            """
            {
                "id": 1,
                "vector": "AAAAPwAAoL8AAEBA",
                "floats": [0.5, -1.25, 3],
                "f16": "ADwAwA==",
                "i8": "/38=",
                "bad": "AACA",
                "null": null
            }
            """,
            ModelBase.SerializerOptions
        )!;

        Assert.Equal([0.5f, -1.25f, 3.0f], row.GetVector());
        Assert.Equal([0.5f, -1.25f, 3.0f], row.GetVector("floats"));
        Assert.Equal([1f, -2f], row.GetVector("f16", VectorDType.F16));
        Assert.Equal([-1f, 127f], row.GetVector("i8", VectorDType.I8));

        Assert.Throws<KeyNotFoundException>(() => row.GetVector("missing"));
        Assert.Throws<TurbopufferInvalidDataException>(() => row.GetVector("bad"));
        Assert.Throws<TurbopufferInvalidDataException>(() => row.GetVector("null"));
        Assert.Throws<TurbopufferInvalidDataException>(() => row.GetVector("id"));
    }

    [Fact]
    public void Columns_VectorColumn_Roundtrips()
    {
        var columns = new Columns()
            .SetColumn("id", [1, 2, 3])
            .SetVectorColumn(
                "vector",
                [
                    [0.5f, -1.25f, 3.0f],
                    null,
                    [1f, 2f],
                ]
            );

        Assert.Equal(["AAAAPwAAoL8AAEBA", null, "AACAPwAAAEA="], columns.Get<string?>("vector"));
        var vectors = columns.GetVectorColumn("vector");
        Assert.Equal(3, vectors.Count);
        Assert.Equal([0.5f, -1.25f, 3.0f], vectors[0]!);
        Assert.Null(vectors[1]);
        Assert.Equal([1f, 2f], vectors[2]!);

        var fromJson = JsonSerializer.Deserialize<Columns>(
            """{"vector": [[1, 2], "ADwAwA=="], "bad": ["AACA"]}""",
            ModelBase.SerializerOptions
        )!;
        Assert.Equal([1f, 2f], fromJson.GetVectorColumn("vector", VectorDType.F16)[0]!);
        Assert.Equal([1f, -2f], fromJson.GetVectorColumn("vector", VectorDType.F16)[1]!);
        Assert.Throws<KeyNotFoundException>(() => fromJson.GetVectorColumn("missing"));
        Assert.Throws<TurbopufferInvalidDataException>(() => fromJson.GetVectorColumn("bad"));
    }

    [Fact]
    public async Task WriteBody_ContainsBase64Vectors()
    {
        // [0.1, 0.2, 0.3] encodes to a string with a '+', which the serializer may escape as
        // +, so the body is checked by parsing it rather than by matching raw text.
        var parameters = new NamespaceWriteParams
        {
            Namespace = "ns",
            UpsertRows =
            [
                new Row().Set("id", 1).SetVector([0.5f, -1.25f, 3.0f]),
                new Row().Set("id", 2).SetVector([0.1f, 0.2f, 0.3f]),
            ],
            UpsertColumns = new Columns()
                .SetColumn("id", [3])
                .SetVectorColumn(
                    "vector",
                    [
                        [1f, 2f],
                    ]
                ),
        };

        var content = parameters.BodyContent()!;
#if NET
        var json = await content.ReadAsStringAsync(TestContext.Current.CancellationToken);
#else
        var json = await content.ReadAsStringAsync();
#endif
        var body = Json(json);

        Assert.Contains("\"AAAAPwAAoL8AAEBA\"", json);
        var rows = body.GetProperty("upsert_rows");
        Assert.Equal("AAAAPwAAoL8AAEBA", rows[0].GetProperty("vector").GetString());
        Assert.Equal("zczMPc3MTD6amZk+", rows[1].GetProperty("vector").GetString());
        Assert.Equal(
            "AACAPwAAAEA=",
            body.GetProperty("upsert_columns").GetProperty("vector")[0].GetString()
        );
    }
}
