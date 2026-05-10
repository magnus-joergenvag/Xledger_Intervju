using System;
using System.Collections.Generic;
using System.Text;

namespace Oppgaver;

public static class Base64Utils
{
    // Base64 alfabetet (for å konvertere mellom 'tegn' og 'index' e.g. "25" -> "Z")
    private const string Alphabet =
        "ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz0123456789+/";

    public static string ToBase64(byte[] data)
    {
        if (data is null)
            throw new ArgumentNullException(nameof(data));

        StringBuilder result = new();

        for (int i = 0; i < data.Length; i += 3)
        {
            // Les opptil 3 bytes. Manglende bytes settes til 0.
            int b1 = data[i];
            int b2 = i + 1 < data.Length ? data[i + 1] : 0;
            int b3 = i + 2 < data.Length ? data[i + 2] : 0;

            // Kombiner 3 bytes til 24 bits.
            int bits = (b1 << 16) | (b2 << 8) | b3;

            // 24 bits deles inn i fire grupper på 6 bits. 
            // Forklaring: 63 er 111111, så ved "x & 63" får vi verdien av kun de 6 siste bits i 'x'.
            result.Append(Alphabet[(bits >> 18) & 63]); 
            result.Append(Alphabet[(bits >> 12) & 63]);

            // Legg til flere grupper hvis vi faktisk har b2 og b3.
            if (i + 1 < data.Length)
                result.Append(Alphabet[(bits >> 6) & 63]);

            if (i + 2 < data.Length)
                result.Append(Alphabet[bits & 63]);
        }

        return result.ToString();
    }

    public static byte[] FromBase64(string encoded)
    {
        if (encoded is null)
            throw new ArgumentNullException(nameof(encoded));

        List<byte> result = new();

        for (int i = 0; i < encoded.Length; i += 4)
        {
            // Les opptil 4 Base64-tegn med å finne index verdi fra Base64-alfabetet.
            int c1 = Alphabet.IndexOf(encoded[i]);
            int c2 = i + 1 < encoded.Length ? Alphabet.IndexOf(encoded[i + 1]) : 0;
            int c3 = i + 2 < encoded.Length ? Alphabet.IndexOf(encoded[i + 2]) : 0;
            int c4 = i + 3 < encoded.Length ? Alphabet.IndexOf(encoded[i + 3]) : 0;

            // Kombiner fire 6-bit grupper til 24 bits.
            int bits = (c1 << 18) | (c2 << 12) | (c3 << 6) | c4;

            // Hent tilbake original-bytes.
            // Forklaring: "value & 255" beholder kun de 8 nederste bites i value, siden 255 = 11111111 i binary
            result.Add((byte)((bits >> 16) & 255));

            if (i + 2 < encoded.Length)
                result.Add((byte)((bits >> 8) & 255));

            if (i + 3 < encoded.Length)
                result.Add((byte)(bits & 255));
        }

        return result.ToArray();
    }
}