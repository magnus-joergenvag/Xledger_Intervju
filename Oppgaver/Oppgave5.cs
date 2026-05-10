using System;
using System.Collections.Generic;
using System.Linq;

namespace Oppgaver;

public static class Oppgave5
{
    public static string Symbolic_Differentiation(string expression)
    /* Kalkulerer symbolic differentiation
    */
    {
        // Gjør om expression streng til en liste av tegn
        List<string> tokens = Tokenize(expression);
        int index = 0;

        // Konverter tokens til et utrykkstre
        Expr parsed = Parse(tokens, ref index);

        // Deriver utrykkstre
        Expr derivative = Derive(parsed);

        return derivative.ToString();
    }

    private class Expr
    {
        // Value er enten en operator/funksjon (e.g. "+", "*", "sin") eller en variabel (e.g. "x" eller "3")
        public string Value { get; }

        // Args inneholder argumentene til operatoren/funksjonen
        public List<Expr> Args { get; }

        public Expr(string value, params Expr[] args)
        {
            Value = value;
            Args = args.ToList();
        }

        // Hvis Args er tom, er verdien en atom.
        public bool IsAtom => Args.Count == 0;

        // Gjør uttrykkstreet tilbake til string.
        public override string ToString()
        {
            if (IsAtom)
                return Value;

            return $"({Value} {string.Join(" ", Args)})";
        }
    }

    private static List<string> Tokenize(string expression)
    /* Gjør om expression streng til en liste av hver character*/
    {
        return expression
            .Replace("(", " ( ") //Sørg for at brackets blir en egen element i lista
            .Replace(")", " ) ")
            .Split(' ', StringSplitOptions.RemoveEmptyEntries) //Ikke inkluder emptystring i lista
            .ToList();
    }

    private static Expr Parse(List<string> tokens, ref int index)
    {
        // Hvis token ikke er "(", er det et atom, f.eks. "x" eller "3".
        if (tokens[index] != "(")
        {
            return new Expr(tokens[index++]);
        }

        index++; // Hopp over "("

        // Første token etter "(" er operatoren eller funksjonen.
        string op = tokens[index++];

        List<Expr> args = new();

        // Les argumenter helt til vi møter ")".
        while (tokens[index] != ")")
        {
            args.Add(Parse(tokens, ref index));
        }

        index++; // Hopp over ")"

        // Lag en node med operator/funksjon og tilhørende argumenter.
        return new Expr(op, args.ToArray());
    }

    private static Expr Derive(Expr e)
    {
        // d/dx(x) = 1
        if (e.Value == "x")
            return Num(1);

        // Konstantledd deriveres til 0, f.eks. d/dx(5) = 0
        if (IsNumber(e.Value))
            return Num(0);

        // Første argument brukes av både funksjoner og operatorer.
        Expr a = e.Args[0];

        // Deriver første argument rekursivt.
        Expr da = Derive(a);

        // Funksjoner har ett argument, f.eks. (sin x), (cos x), (ln x)
        if (e.Args.Count == 1)
        {
            return e.Value switch
            {
                // d/dx(sin(a)) = cos(a) * a'
                "sin" => Mul(Cos(a), da),

                // d/dx(cos(a)) = -1 * sin(a) * a'
                "cos" => Mul(Mul(Num(-1), Sin(a)), da),

                // d/dx(tan(a)) = a' / cos(a)^2
                "tan" => Div(da, Pow(Cos(a), Num(2))),

                // d/dx(exp(a)) = exp(a) * a'
                "exp" => Mul(Exp(a), da),

                // d/dx(ln(a)) = a' / a
                "ln"  => Div(da, a),

                _ => throw new ArgumentException($"Unknown function: {e.Value}")
            };
        }

        // Operatorer har to argumenter, f.eks. (+ a b), (* a b)
        Expr b = e.Args[1];

        // Deriver andre argument rekursivt.
        Expr db = Derive(b);

        return e.Value switch
        {
            // d/dx(a + b) = a' + b'
            "+" => Add(da, db),

            // d/dx(a - b) = a' - b'
            "-" => Sub(da, db),

            // Produktregelen:
            // d/dx(a * b) = a' * b + a * b'
            "*" => Add(
                Mul(da, b),
                Mul(a, db)
            ),

            // Kvotientregelen:
            // d/dx(a / b) = (a' * b - a * b') / b^2
            "/" => Div(
                Sub(Mul(da, b), Mul(a, db)),
                Pow(b, Num(2))
            ),

            // Håndter potentregel
            "^" => DerivePower(a, b, da, db),

            _ => throw new ArgumentException($"Unknown operator: {e.Value}")
        };
    }

    private static Expr DerivePower(Expr baseExpr, Expr exponent, Expr dBase, Expr dExponent)
    {
        // Vanlig power rule: d(x^n) = n * x^(n-1) * x'
        if (IsNumber(exponent.Value))
        {
            int n = int.Parse(exponent.Value);

            return Mul(
                Mul(Num(n), Pow(baseExpr, Num(n - 1))),
                dBase
            );
        }

        // Generell regel: d(f^g) = f^g * (g' ln(f) + g f'/f)
        return Mul(
            Pow(baseExpr, exponent),
            Add(
                Mul(dExponent, Ln(baseExpr)),
                Mul(exponent, Div(dBase, baseExpr))
            )
        );
    }

    //---Hjelpefunksjoner---

    private static Expr Add(Expr a, Expr b)
    /* Lag addisjonsutrykk*/
    {
        // 0 + b = b
        if (IsZero(a)) return b;

        // a + 0 = a
        if (IsZero(b)) return a;

        // Hvis begge er tall, regn ut svaret direkte.
        if (IsNumber(a.Value) && IsNumber(b.Value))
            return Num(int.Parse(a.Value) + int.Parse(b.Value));

        return new Expr("+", a, b);
    }

    private static Expr Sub(Expr a, Expr b)
    /* Lag subtraksjonsuttrykk */
    {
        // a - 0 = a
        if (IsZero(b)) return a;

        // Hvis begge er tall, regn ut svaret direkte.
        if (IsNumber(a.Value) && IsNumber(b.Value))
            return Num(int.Parse(a.Value) - int.Parse(b.Value));

        return new Expr("-", a, b);
    }

    private static Expr Mul(Expr a, Expr b)
    /* Lag multiplikasjonsuttrykk*/
    {
        // 0 * b = 0 og a * 0 = 0
        if (IsZero(a) || IsZero(b)) return Num(0);

        // 1 * b = b
        if (IsOne(a)) return b;

        // a * 1 = a
        if (IsOne(b)) return a;

        // Hvis begge er tall, regn ut svaret direkte.
        if (IsNumber(a.Value) && IsNumber(b.Value))
            return Num(int.Parse(a.Value) * int.Parse(b.Value));

        return new Expr("*", a, b);
    }

    private static Expr Div(Expr a, Expr b)
    /* Lag divisjonsutrykk */
    {
        // 0 / b = 0
        if (IsZero(a)) return Num(0);

        // a / 1 = a
        if (IsOne(b)) return a;

        // Hvis begge er tall, regn ut svaret direkte.
        if (IsNumber(a.Value) && IsNumber(b.Value))
            return Num(int.Parse(a.Value) / int.Parse(b.Value));

        return new Expr("/", a, b);
    }

    private static Expr Pow(Expr a, Expr b)
    /* Lag et potensuttrykk */
    {
        // a^0 = 1
        if (IsZero(b)) return Num(1);

        // a^1 = a
        if (IsOne(b)) return a;

        // Hvis begge er tall, regn ut svaret direkte.
        if (IsNumber(a.Value) && IsNumber(b.Value))
            return Num((int)Math.Pow(int.Parse(a.Value), int.Parse(b.Value)));

        return new Expr("^", a, b);
    }

    // Lager et sin-uttrykk.
    private static Expr Sin(Expr a) => new("sin", a);

    // Lager et cos-uttrykk.
    private static Expr Cos(Expr a) => new("cos", a);

    // Lager et exp-uttrykk.
    private static Expr Exp(Expr a) => new("exp", a);

    // Lager et ln-uttrykk.
    private static Expr Ln(Expr a) => new("ln", a);

    // Lager et talluttrykk.
    private static Expr Num(int n) => new(n.ToString());

    // Sjekker om en string representerer et heltall.
    private static bool IsNumber(string value)
    {
        return int.TryParse(value, out _);
    }

    // Sjekker om uttrykket er tallet 0.
    private static bool IsZero(Expr e)
    {
        return e.Value == "0" && e.IsAtom;
    }

    // Sjekker om uttrykket er tallet 1.
    private static bool IsOne(Expr e)
    {
        return e.Value == "1" && e.IsAtom;
    }
}