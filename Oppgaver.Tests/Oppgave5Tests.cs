using Xunit;

namespace Oppgaver.Tests;

public class Oppgave5Tests
{
    [Theory]
    [InlineData("x", "1")]
    [InlineData("5", "0")]
    [InlineData("(+ x 2)", "1")]
    [InlineData("(* 1 x)", "1")]
    [InlineData("(^ x 3)", "(* 3 (^ x 2))")]
    [InlineData("(cos x)", "(* -1 (sin x))")]
    [InlineData("(sin x)", "(cos x)")]
    [InlineData("(exp x)", "(exp x)")]
    [InlineData("(ln x)", "(/ 1 x)")]
    [InlineData("(* (+ x 3) 5)", "5")]
    public void Differentiates(string input, string expected)
    {
        string actual = Oppgave5.Symbolic_Differentiation(input);

        Assert.Equal(expected, actual);
    }
}