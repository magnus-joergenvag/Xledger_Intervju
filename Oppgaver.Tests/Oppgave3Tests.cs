using Xunit;

namespace Oppgaver.Tests;

public class Oppgave3Tests
{
    [Theory]
    [InlineData("", 0)]
    [InlineData("5", 5)]
    [InlineData("1 2 +", 3)]
    [InlineData("5 1 2 + 4 * + 3 -", 14)]
    [InlineData("2 3 *", 6)]
    [InlineData("10 2 /", 5)]
    [InlineData("10 2 -", 8)]
    [InlineData("2 3 4 + *", 14)]
    public void CalculatesReversePolishExpression(string expression, double expected)
    {
        double actual = Oppgave3.Calculate(expression);

        Assert.Equal(expected, actual);
    }
}