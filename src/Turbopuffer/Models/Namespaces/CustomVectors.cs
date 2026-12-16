using System;
using System.Runtime.InteropServices;
using System.Text.Json;

namespace Turbopuffer.Models.Namespaces;

/// <summary>
/// The element type of a dense vector, which determines how a base64-encoded vector
/// is decoded.
/// </summary>
public enum VectorDType
{
    /// <summary>
    /// 32-bit IEEE 754 float (4 little-endian bytes per element), e.g. <c>[N]f32</c>.
    /// </summary>
    F32,

    /// <summary>
    /// 16-bit IEEE 754 half-precision float (2 little-endian bytes per element), e.g.
    /// <c>[N]f16</c>.
    /// </summary>
    F16,

    /// <summary>
    /// Signed 8-bit integer (1 byte per element), e.g. <c>[N]i8</c>.
    /// </summary>
    I8,
}

/// <summary>
/// Helpers for base64-encoded dense vectors.
///
/// <para>The API accepts a dense vector on write as a base64 string of its
/// little-endian f32 bytes, which is much smaller and faster to serialize than an
/// array of JSON numbers. Queries return vectors the same way when the request sets
/// <c>VectorEncoding = VectorEncoding.Base64</c> (<c>"vector_encoding": "base64"</c>),
/// encoded in the vector attribute's own type: f32 as 4 little-endian bytes per
/// element, f16 as 2 little-endian bytes, and i8 as 1 signed byte. Use
/// <see cref="Decode(string, VectorDType)"/> with the matching
/// <see cref="VectorDType"/> to decode them.</para>
/// </summary>
public static class Vectors
{
    /// <summary>
    /// Encodes a vector as a base64 string of its little-endian f32 bytes, the
    /// format the API accepts for dense vectors on write.
    /// </summary>
    public static string Encode(ReadOnlySpan<float> vector)
    {
        var bytes = MemoryMarshal.AsBytes(vector);
        if (BitConverter.IsLittleEndian)
        {
#if NET
            return Convert.ToBase64String(bytes);
#else
            return Convert.ToBase64String(bytes.ToArray());
#endif
        }

        var swapped = bytes.ToArray();
        for (var i = 0; i < swapped.Length; i += sizeof(float))
        {
            Array.Reverse(swapped, i, sizeof(float));
        }
        return Convert.ToBase64String(swapped);
    }

    /// <summary>
    /// Decodes a base64-encoded vector whose elements are of the given type.
    /// </summary>
    /// <exception cref="FormatException">
    /// Thrown when <paramref name="base64"/> isn't valid base64, or its length isn't
    /// a multiple of the element size.
    /// </exception>
    public static float[] Decode(string base64, VectorDType dtype = VectorDType.F32)
    {
        var bytes = Convert.FromBase64String(base64);
        var size = ElementSize(dtype);
        if (bytes.Length % size != 0)
        {
            throw new FormatException(
                $"Base64 vector has {bytes.Length} bytes, which is not a multiple of the {size}-byte {dtype} element size"
            );
        }

        var result = new float[bytes.Length / size];
        switch (dtype)
        {
            case VectorDType.F32:
                if (!BitConverter.IsLittleEndian)
                {
                    for (var i = 0; i < bytes.Length; i += sizeof(float))
                    {
                        Array.Reverse(bytes, i, sizeof(float));
                    }
                }
                MemoryMarshal.Cast<byte, float>(bytes).CopyTo(result);
                break;
            case VectorDType.F16:
                for (var i = 0; i < result.Length; i++)
                {
                    result[i] = HalfToSingle((ushort)(bytes[2 * i] | (bytes[2 * i + 1] << 8)));
                }
                break;
            case VectorDType.I8:
                for (var i = 0; i < result.Length; i++)
                {
                    result[i] = (sbyte)bytes[i];
                }
                break;
        }
        return result;
    }

    /// <summary>
    /// Decodes a vector from its JSON representation: either a base64 string (see
    /// <see cref="Decode(string, VectorDType)"/>) or an array of numbers, in which
    /// case <paramref name="dtype"/> is ignored.
    /// </summary>
    /// <exception cref="FormatException">
    /// Thrown when <paramref name="element"/> is neither a valid base64 vector nor an
    /// array of numbers.
    /// </exception>
    public static float[] Decode(JsonElement element, VectorDType dtype = VectorDType.F32)
    {
        switch (element.ValueKind)
        {
            case JsonValueKind.String:
                return Decode(element.GetString()!, dtype);
            case JsonValueKind.Array:
                var result = new float[element.GetArrayLength()];
                var i = 0;
                foreach (var item in element.EnumerateArray())
                {
                    if (item.ValueKind != JsonValueKind.Number)
                    {
                        throw new FormatException(
                            $"Vector array elements must be numbers, not {item.ValueKind}"
                        );
                    }
                    result[i++] = item.GetSingle();
                }
                return result;
            default:
                throw new FormatException(
                    $"Vector must be a base64 string or an array of numbers, not {element.ValueKind}"
                );
        }
    }

    static int ElementSize(VectorDType dtype) =>
        dtype switch
        {
            VectorDType.F32 => 4,
            VectorDType.F16 => 2,
            VectorDType.I8 => 1,
            _ => throw new ArgumentOutOfRangeException(nameof(dtype), dtype, null),
        };

    static float HalfToSingle(ushort bits)
    {
#if NET
        return (float)BitConverter.Int16BitsToHalf((short)bits);
#else
        var negative = (bits & 0x8000) != 0;
        var exponent = (bits >> 10) & 0x1F;
        var mantissa = bits & 0x3FF;
        double value;
        if (exponent == 0)
        {
            // Zero or subnormal: mantissa * 2^-24.
            value = mantissa / 16777216.0;
        }
        else if (exponent == 0x1F)
        {
            value = mantissa == 0 ? double.PositiveInfinity : double.NaN;
        }
        else
        {
            value = (1 + mantissa / 1024.0) * Math.Pow(2, exponent - 15);
        }
        return (float)(negative ? -value : value);
#endif
    }
}
