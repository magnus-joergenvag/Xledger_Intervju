using System;
using System.Text;

namespace Oppgaver;

public static class Oppgave1
{
    public static string BegrensPåfølgendeTegn(string input, int max_antall)
    {
        /* Returnerer en ny streng lik input_string som er lik, men maks max_antall påfølgende like tegn.*/
        
        // Håndter spesialtilfeller
        if (input is null)
        {
            throw new ArgumentNullException(nameof(input));
        }
        if (input.Length == 0)
        {
            return "";
        }
        if (max_antall <= 0)
        {
            return "";
        }

        // StringBuilder bygger effektivt ny streng i C#
        StringBuilder output = new StringBuilder();

        // Hold styr på forrige tegn + antall påfølgende like tegn
        char? forrige_tegn = null;
        int antall_like = 0;

        // Loop gjennom input string, og legg til tegn til output string kun hvis max_antall ikke er overskridet.
        foreach (char tegn in input)
        {  
            if (tegn == forrige_tegn)
            {
                antall_like++;
            }
            else
            {
                forrige_tegn = tegn;
                antall_like = 1;
            }

            if (antall_like <= max_antall)
            {
                output.Append(tegn);
            }
        }

        return output.ToString();
    }
}


