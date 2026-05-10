using System;
using System.Collections.Generic;

namespace Oppgaver;

public static class Oppgave3
{
    public static double Calculate(string expression)
    /* En kalkulator for å evaluere polish expressions  */
    {
        if (string.IsNullOrWhiteSpace(expression))
            return 0;
            
        // Stack for å holde styr på kalkulasjon underveis
        Stack<double> stack = new();

        foreach (string token in expression.Split(' '))
        {
            if (double.TryParse(token, out double number)) // Hvis token er et nummer: push til stack
            
            {
                stack.Push(number);
            }
            else // Hvis token er en operator: pop de to øverste tallene fra stack, gjennomfør kalkulasjon, og push svaret til stack
            { 
                double b = stack.Pop();
                double a = stack.Pop();

                double result = token switch
                {
                    "+" => a + b,
                    "-" => a - b,
                    "*" => a * b,
                    "/" => a / b,
                    _ => throw new ArgumentException($"Invalid operator: {token}")
                };

                stack.Push(result);
            }
        }
        //Endelig svaret ligger nå på toppen av stacken
        return stack.Pop();
    }
}