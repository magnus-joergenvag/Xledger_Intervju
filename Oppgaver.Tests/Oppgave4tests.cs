using System.Text;
using Xunit;

namespace Oppgaver.Tests;

public class Oppgave4Tests
{
    [Theory]
    [InlineData("this is a bytestring!", "dGhpcyBpcyBhIGJ5dGVzdHJpbmch")]
    [InlineData("", "")]
    [InlineData("f", "Zg")]
    [InlineData("fo", "Zm8")]
    [InlineData("foo", "Zm9v")]
    [InlineData("hello", "aGVsbG8")]
    public void EncodesText(string input, string expected)
    {
        byte[] data = Encoding.ASCII.GetBytes(input);

        string actual = Base64Utils.ToBase64(data);

        Assert.Equal(expected, actual);
    }

    [Theory]
    [InlineData("dGhpcyBpcyBhIGJ5dGVzdHJpbmch", "this is a bytestring!")]
    [InlineData("", "")]
    [InlineData("Zg", "f")]
    [InlineData("Zm8", "fo")]
    [InlineData("Zm9v", "foo")]
    [InlineData("aGVsbG8", "hello")]
    public void DecodesText(string encoded, string expected)
    {
        byte[] actual = Base64Utils.FromBase64(encoded);

        Assert.Equal(Encoding.ASCII.GetBytes(expected), actual);
    }

    [Fact]
    public void EncodesSingleZeroByte()
    {
        byte[] data = { 0 };

        string actual = Base64Utils.ToBase64(data);

        Assert.Equal("AA", actual);
    }

    [Fact]
    public void DecodesSingleZeroByte()
    {
        byte[] actual = Base64Utils.FromBase64("AA");

        Assert.Equal(new byte[] { 0 }, actual);
    }
}