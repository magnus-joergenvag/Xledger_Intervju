using System;
using Oppgaver;
using Xunit;

namespace Oppgaver.Tests;

public class Oppgave1Tests
{
    [Theory]
    [InlineData("abbb", 2, "abb")]
    [InlineData("aabb", 1, "ab")]
    [InlineData("cccaabbb", 1, "cab")]
    [InlineData("aabbcc", 3, "aabbcc")]
    [InlineData("", 2, "")]
    [InlineData("aaaa", 0, "")]
    [InlineData("aaaa", -2, "")]
    [InlineData("aaaa", 2, "aa")]
    [InlineData("abc", 1, "abc")]
    [InlineData("aaabbaaaaa", 2, "aabbaa")]
    public void Returnerer_Forventet_Resultat(
        string input,
        int max_antall,
        string expected
    )
    {
        string actual = Oppgave1.BegrensPåfølgendeTegn(input, max_antall);
        Assert.Equal(expected, actual);
    }

    [Fact]
    public void Exception_Hvis_Input_Null()
    {
        Assert.Throws<ArgumentNullException>(() =>
            Oppgave1.BegrensPåfølgendeTegn(null!, 2));
    }
}
