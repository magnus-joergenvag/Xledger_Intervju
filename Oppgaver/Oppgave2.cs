using System;
using System.Collections.Generic;

namespace Oppgaver;

public static class Oppgave2
{
    public static Dictionary<string, int> ParseMolecule(string formula)
    {
        // Stack brukes fordi parenteser kan være nøstet. Hver dictionary representerer et nivå i formelen.
        Stack<Dictionary<string, int>> molecule_stack = new();
        molecule_stack.Push(new Dictionary<string, int>());

        for (int i = 0; i < formula.Length;)
        {
            char c = formula[i];

            // Start på en ny gruppe hvis venstre-parentes
            if (c is '(' or '[' or '{')
            {
                molecule_stack.Push(new Dictionary<string, int>());
                i++;
            }
            // Slutt gruppe hvis høyre-parentes 
            else if (c is ')' or ']' or '}')
            {
                // Hent gruppen fra toppen av stacken og less tallet som kommer etter parentesen
                Dictionary<string, int> group = molecule_stack.Pop();
                i++;
                int multiplier = ReadNumber(formula, ref i);

                // Legg til antall for hvert atom inne i parantesen
                foreach (var pair in group)
                {
                    Add(molecule_stack.Peek(), pair.Key, pair.Value * multiplier);
                }
            }
            // Ellers forventer vi et atomnavn (for eksempel H, O, Mg eller Fe.) 
            else
            {
                //Les atomet og eventuelt tallet som kommer etter
                string atom = ReadAtom(formula, ref i);
                int count = ReadNumber(formula, ref i);

                //Legg atomet til i stacken.
                Add(molecule_stack.Peek(), atom, count);
            }
        }

        // Til slutt ligger hele molekylet igjen øverst på stacken.
        return molecule_stack.Pop();
    }

    private static string ReadAtom(string formula, ref int i)
    /* Hjelpefunksjon til å lese verdien på et atom som starter på index "i" i "formula"*/
    {
        int start = i++;

        // Et atomnavn kan ha små bokstaver etter en stor, f.eks. Mg
        while (i < formula.Length && char.IsLower(formula[i]))
            i++;

        return formula[start..i];
    }

    private static int ReadNumber(string formula, ref int i)
    /* Hjelpefunksjon til å lese det 'eventuelle' tallet som står under index "i" i "formula" */
    {
        int number = 0;

        // Leser hele tallet, ikke bare ett siffer.
        while (i < formula.Length && char.IsDigit(formula[i]))
        {
            number = number * 10 + formula[i] - '0';
            i++;
        }

        // Hvis det ikke står noe tall, betyr det 1.
        return number == 0 ? 1 : number;
    }

    private static void Add(Dictionary<string, int> dict, string atom, int count)
    {
        // Legger til nytt atom, eller øk antallet hvis det finnes fra før.
        dict[atom] = dict.GetValueOrDefault(atom) + count;
    }
}