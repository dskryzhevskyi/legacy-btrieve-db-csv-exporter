using System.Text;
using BtvExporter.Decoding;
using BtvExporter.Models;
using Xunit;

namespace BtvExporter.Tests;

/// <summary>
/// Unit tests for <see cref="BinaryFieldDecoder"/> field decoding and validation heuristics.
/// </summary>
public sealed class BinaryFieldDecoderTests
{
    /// <summary>
    /// Verifies that a zero exponent byte in a <see cref="FieldKind.Real48"/> field decodes to zero.
    /// </summary>
    [Fact]
    public void ReadFieldAsString_Real48_Zero_ReturnsZero()
    {
        var buffer = new byte[6];
        var field = new FieldSpec("Val", 0, 6, FieldKind.Real48);

        var result = BinaryFieldDecoder.ReadFieldAsString(buffer, field);

        Assert.Equal("0", result);
    }

    /// <summary>
    /// Verifies decoding of positive and negative Borland <see cref="FieldKind.Real48"/> values.
    /// </summary>
    [Fact]
    public void ReadFieldAsString_Real48_PositiveAndNegative_DecodesAccurately()
    {
        // Real48 for 1.0: exp = 129 (0x81), mantissa = 1.0 -> bytes: 81 00 00 00 00 00
        var oneBytes = new byte[] { 0x81, 0x00, 0x00, 0x00, 0x00, 0x00 };
        // Real48 for -2.5: exp = 130 (0x82), mantissa = 1.25 (bit 38 set -> 0x20 in byte[5]), sign bit 0x80 -> 0xA0
        var negTwoHalfBytes = new byte[] { 0x82, 0x00, 0x00, 0x00, 0x00, 0xA0 };

        var field = new FieldSpec("Val", 0, 6, FieldKind.Real48);

        Assert.Equal("1", BinaryFieldDecoder.ReadFieldAsString(oneBytes, field));
        Assert.Equal("-2.5", BinaryFieldDecoder.ReadFieldAsString(negTwoHalfBytes, field));
    }

    /// <summary>
    /// Verifies that <see cref="FieldKind.ShortString"/> clamps oversized length prefixes and trims trailing padding.
    /// </summary>
    [Fact]
    public void ReadFieldAsString_ShortString_ClampsLengthAndTrimsTrailingPadding()
    {
        var buffer = new byte[10];
        buffer[0] = 50; // declared length larger than field capacity (9 chars)
        Encoding.ASCII.GetBytes("ABC   \0\0\0").CopyTo(buffer, 1);

        var field = new FieldSpec("Code", 0, 10, FieldKind.ShortString);

        var result = BinaryFieldDecoder.ReadFieldAsString(buffer, field);

        Assert.Equal("ABC", result);
    }

    /// <summary>
    /// Verifies that <see cref="FieldKind.ByteBool"/> maps zero to <c>False</c> and non-zero to <c>True</c>.
    /// </summary>
    [Fact]
    public void ReadFieldAsString_ByteBool_MapsZeroToFalseAndNonZeroToTrue()
    {
        var buffer = new byte[] { 0, 1 };

        Assert.Equal("False", BinaryFieldDecoder.ReadFieldAsString(buffer, new FieldSpec("Flag", 0, 1, FieldKind.ByteBool)));
        Assert.Equal("True", BinaryFieldDecoder.ReadFieldAsString(buffer, new FieldSpec("Flag", 1, 1, FieldKind.ByteBool)));
    }

    /// <summary>
    /// Verifies detection of empty (<c>0x00</c>) and filler (<c>0xFF</c>) record buffers.
    /// </summary>
    [Fact]
    public void IsAllZeroOrFill_DetectsEmptyAndFillerRecords()
    {
        var zeros = new byte[16];
        var filled = Enumerable.Repeat((byte)0xFF, 16).ToArray();
        var data = new byte[16];
        data[7] = 0x42;

        Assert.True(BinaryFieldDecoder.IsAllZeroOrFill(zeros));
        Assert.True(BinaryFieldDecoder.IsAllZeroOrFill(filled));
        Assert.False(BinaryFieldDecoder.IsAllZeroOrFill(data));
    }

    /// <summary>
    /// Verifies that invalid <see cref="FieldKind.ShortString"/> lengths and <see cref="FieldKind.ByteBool"/> values are flagged.
    /// </summary>
    [Fact]
    public void IsFieldSuspicious_FlagsInvalidShortStringAndByteBool()
    {
        var badString = new byte[6];
        badString[0] = 10; // exceeds capacity 5

        var badBool = new byte[] { 2 }; // > 1

        Assert.True(BinaryFieldDecoder.IsFieldSuspicious(badString, new FieldSpec("S", 0, 6, FieldKind.ShortString)));
        Assert.True(BinaryFieldDecoder.IsFieldSuspicious(badBool, new FieldSpec("B", 0, 1, FieldKind.ByteBool)));
    }
}