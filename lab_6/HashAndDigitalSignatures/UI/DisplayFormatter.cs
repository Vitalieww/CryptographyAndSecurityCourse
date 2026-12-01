using System.Numerics;
using HashAndDigitalSignatures.Models;

namespace HashAndDigitalSignatures.UI;

/// <summary>
/// Formats cryptographic outputs, bit lengths, truncated big integers, and verification cards.
/// </summary>
public static class DisplayFormatter
{
    public static void PrintHeader(string title)
    {
        Console.ForegroundColor = ConsoleColor.Cyan;
        Console.WriteLine("==============================================================================");
        Console.WriteLine($"  {title}");
        Console.WriteLine("==============================================================================");
        Console.ResetColor();
    }

    public static void PrintSubHeader(string title)
    {
        Console.ForegroundColor = ConsoleColor.Yellow;
        Console.WriteLine($"\n--- {title} ---");
        Console.ResetColor();
    }

    public static string Abbreviate(BigInteger value, int head = 28, int tail = 24)
    {
        string s = value.ToString();
        if (s.Length <= head + tail + 5) return s;
        return $"{s[..head]} ... {s[^tail..]} ({s.Length} digits, {value.GetBitLength()} bits)";
    }

    public static void PrintDigest(HashDigest d, string context)
    {
        Console.WriteLine($"[{context}] Algorithm : {d.Algorithm}");
        Console.WriteLine($"  Hexadecimal (128-bit) : {d.Hex}");
        Console.WriteLine($"  Decimal (BigInteger)  : {d.DecimalValue} ({d.BitLength} bits)");
    }

    public static void PrintRsaResult(RsaSignatureResult r)
    {
        PrintHeader("TASK 2: RSA DIGITAL SIGNATURE (>= 3072-BIT) WITH MD2");
        Console.WriteLine($"Student Order k = 26 -> i = (26 mod 24) + 1 = 3 -> MD2");
        PrintDigest(r.Digest, "Original Message m");

        PrintSubHeader("RSA Key Generation");
        Console.WriteLine($"  p        = {Abbreviate(r.P)}");
        Console.WriteLine($"  q        = {Abbreviate(r.Q)}");
        Console.WriteLine($"  n = p*q  = {Abbreviate(r.N)}");
        Console.WriteLine($"  phi(n)   = {Abbreviate(r.Phi)}");
        Console.WriteLine($"  e        = {r.E} (gcd(e, phi(n)) = 1)");
        Console.WriteLine($"  d        = {Abbreviate(r.D)}");

        PrintSubHeader("RSA Signing & Verification");
        Console.WriteLine($"  Signature S = h^d mod n       : {Abbreviate(r.Signature)}");
        Console.WriteLine($"  Recovered h' = S^e mod n      : {r.RecoveredDigest}");
        Console.WriteLine($"  Original  h  = MD2(m)_dec     : {r.Digest.DecimalValue}");
        PrintStatus("RSA Signature Verification (Original m)", r.IsValid);

        PrintSubHeader("Tamper Detection Test (Modified Message m')");
        PrintDigest(r.TamperedDigest, "Tampered Message m'");
        PrintStatus("RSA Signature Verification (Tampered m')", r.TamperedIsValid, expectFalse: true);
    }

    public static void PrintElGamalResult(ElGamalSignatureResult eg)
    {
        PrintHeader("TASK 3: ELGAMAL DIGITAL SIGNATURE (2048-BIT p, g = 2) WITH MD5");
        Console.WriteLine($"Student Order k = 26 -> i = (26 mod 24) + 1 = 3 -> MD5");
        PrintDigest(eg.Digest, "Original Message m");

        PrintSubHeader("ElGamal Domain & Key Generation");
        Console.WriteLine($"  p (2048-bit) = {Abbreviate(eg.P)}");
        Console.WriteLine($"  g            = {eg.G}");
        Console.WriteLine($"  x (private)  = {Abbreviate(eg.X)}");
        Console.WriteLine($"  y = g^x mod p= {Abbreviate(eg.Y)}");

        PrintSubHeader("ElGamal Signing & Verification");
        Console.WriteLine($"  k (ephemeral)= {Abbreviate(eg.K)} (gcd(k, p-1) = 1)");
        Console.WriteLine($"  r = g^k mod p= {Abbreviate(eg.R)}");
        Console.WriteLine($"  s            = {Abbreviate(eg.S)}");
        Console.WriteLine($"  LHS = g^h mod p         : {Abbreviate(eg.VerificationLhs)}");
        Console.WriteLine($"  RHS = (y^r * r^s) mod p : {Abbreviate(eg.VerificationRhs)}");
        PrintStatus("ElGamal Signature Verification (Original m)", eg.IsValid);

        PrintSubHeader("Tamper Detection Test (Modified Message m')");
        PrintDigest(eg.TamperedDigest, "Tampered Message m'");
        Console.WriteLine($"  LHS' = g^h' mod p       : {Abbreviate(eg.TamperedLhs)}");
        PrintStatus("ElGamal Signature Verification (Tampered m')", eg.TamperedIsValid, expectFalse: true);
    }

    private static void PrintStatus(string label, bool valid, bool expectFalse = false)
    {
        bool ok = expectFalse ? !valid : valid;
        Console.ForegroundColor = ok ? ConsoleColor.Green : ConsoleColor.Red;
        string verdict = valid ? "VALID (MATCH)" : "INVALID (REJECTED)";
        Console.WriteLine($"  => {label}: {verdict}");
        Console.ResetColor();
    }
}
