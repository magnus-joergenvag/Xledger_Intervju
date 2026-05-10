using System.Collections.Generic;
using Xunit;
using Oppgaver;

namespace Oppgaver.Tests;

public class Oppgave2Tests
{
    [Theory]
    [InlineData("H2O", "H", 2)]
    [InlineData("H2O", "O", 1)]
    [InlineData("Mg(OH)2", "Mg", 1)]
    [InlineData("Mg(OH)2", "O", 2)]
    [InlineData("Mg(OH)2", "H", 2)]
    [InlineData("K4[ON(SO3)2]2", "K", 4)]
    [InlineData("K4[ON(SO3)2]2", "O", 14)]
    [InlineData("K4[ON(SO3)2]2", "N", 2)]
    [InlineData("K4[ON(SO3)2]2", "S", 4)]
    [InlineData("Fe(NO3)2", "Fe", 1)]
    [InlineData("Fe(NO3)2", "N", 2)]
    [InlineData("Fe(NO3)2", "O", 6)]
    public void ParsesMolecule(string formula, string atom, int expected)
    {
        Dictionary<string, int> result = Oppgave2.ParseMolecule(formula);

        Assert.Equal(expected, result[atom]);
    }
}