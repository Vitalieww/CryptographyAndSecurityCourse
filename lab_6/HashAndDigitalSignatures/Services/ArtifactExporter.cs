using System.Numerics;
using System.Text;
using System.Text.Json;
using HashAndDigitalSignatures.Models;

namespace HashAndDigitalSignatures.Services;

/// <summary>
/// Exports exact numerical results to JSON (for cross-verification) and generates a Wolfram Language script.
/// </summary>
public static class ArtifactExporter
{
    public static void ExportResultsJson(
        string path,
        string messagePath,
        int charCount,
        int byteCount,
        RsaSignatureResult rsa,
        ElGamalSignatureResult elgamal)
    {
        Directory.CreateDirectory(Path.GetDirectoryName(path)!);

        var payload = new
        {
            student = new { name = "Vitalie Vasilean", group = "FAF-241", orderK = 26, hashIndexI = 3 },
            message = new { path = messagePath, chars = charCount, utf8Bytes = byteCount },
            task2_rsa = new
            {
                hashAlgorithm = rsa.Digest.Algorithm,
                hashHex = rsa.Digest.Hex,
                hashDec = rsa.Digest.DecimalValue.ToString(),
                hashBits = rsa.Digest.BitLength,
                p = rsa.P.ToString(),
                pBits = rsa.P.GetBitLength(),
                q = rsa.Q.ToString(),
                qBits = rsa.Q.GetBitLength(),
                n = rsa.N.ToString(),
                nBits = rsa.N.GetBitLength(),
                phi = rsa.Phi.ToString(),
                e = rsa.E.ToString(),
                d = rsa.D.ToString(),
                signature = rsa.Signature.ToString(),
                recoveredDigest = rsa.RecoveredDigest.ToString(),
                isValid = rsa.IsValid,
                tamperedHashHex = rsa.TamperedDigest.Hex,
                tamperedHashDec = rsa.TamperedDigest.DecimalValue.ToString(),
                tamperedIsValid = rsa.TamperedIsValid
            },
            task3_elgamal = new
            {
                hashAlgorithm = elgamal.Digest.Algorithm,
                hashHex = elgamal.Digest.Hex,
                hashDec = elgamal.Digest.DecimalValue.ToString(),
                hashBits = elgamal.Digest.BitLength,
                p = elgamal.P.ToString(),
                pBits = elgamal.P.GetBitLength(),
                g = elgamal.G.ToString(),
                x = elgamal.X.ToString(),
                y = elgamal.Y.ToString(),
                k = elgamal.K.ToString(),
                r = elgamal.R.ToString(),
                s = elgamal.S.ToString(),
                lhs = elgamal.VerificationLhs.ToString(),
                rhs = elgamal.VerificationRhs.ToString(),
                isValid = elgamal.IsValid,
                tamperedHashHex = elgamal.TamperedDigest.Hex,
                tamperedHashDec = elgamal.TamperedDigest.DecimalValue.ToString(),
                tamperedLhs = elgamal.TamperedLhs.ToString(),
                tamperedIsValid = elgamal.TamperedIsValid
            }
        };

        string json = JsonSerializer.Serialize(payload, new JsonSerializerOptions { WriteIndented = true });
        File.WriteAllText(path, json, new UTF8Encoding(encoderShouldEmitUTF8Identifier: false));
    }

    public static void ExportWolframScript(
        string path,
        string messageText,
        RsaSignatureResult rsa,
        ElGamalSignatureResult elgamal)
    {
        Directory.CreateDirectory(Path.GetDirectoryName(path)!);
        string escapedMsg = messageText.Replace("\\", "\\\\").Replace("\"", "\\\"");

        var sb = new StringBuilder();
        sb.AppendLine("(* ========================================================================= *)");
        sb.AppendLine("(* Laboratory Work No. 6: Hash Functions & Digital Signatures                *)");
        sb.AppendLine("(* Student: Vitalie Vasilean | Group: FAF-241 | Order number k = 26          *)");
        sb.AppendLine("(* Formula: i = Mod[26, 24] + 1 = 3 -> Task 2: MD2 (RSA), Task 3: MD5 (ElGamal) *)");
        sb.AppendLine("(* ========================================================================= *)");
        sb.AppendLine();
        sb.AppendLine("(* 1. Load Lab 2 recovered plaintext message m (Variant 23) *)");
        sb.AppendLine($"m = \"{escapedMsg}\";");
        sb.AppendLine();
        sb.AppendLine("(* 2. Student index calculation *)");
        sb.AppendLine("kStudent = 26;");
        sb.AppendLine("iAlgo = Mod[kStudent, 24] + 1; (* Result: 3 *)");
        sb.AppendLine("Print[\"Selected algorithm index i = \", iAlgo];");
        sb.AppendLine();
        sb.AppendLine("(* ========================================================================= *)");
        sb.AppendLine("(* TASK 2: RSA DIGITAL SIGNATURE (>= 3072 bits) WITH MD2                     *)");
        sb.AppendLine("(* ========================================================================= *)");
        sb.AppendLine("(* Compute MD2 hash in Wolfram Mathematica and convert to decimal integer *)");
        sb.AppendLine("hMD2Hex = Hash[m, \"MD2\", \"HexString\"];");
        sb.AppendLine("hMD2 = FromDigits[hMD2Hex, 16];");
        sb.AppendLine($"(* Expected MD2 hex: {rsa.Digest.Hex} *)");
        sb.AppendLine($"(* Expected MD2 dec: {rsa.Digest.DecimalValue} *)");
        sb.AppendLine();
        sb.AppendLine("(* Key generation: two 1536-bit primes -> n >= 3072 bits *)");
        sb.AppendLine("(* Fresh interactive generation in Mathematica: *)");
        sb.AppendLine("(* pRSA = RandomPrime[{2^1535 + 2^1534, 2^1536 - 1}]; *)");
        sb.AppendLine("(* qRSA = RandomPrime[{2^1535 + 2^1534, 2^1536 - 1}]; *)");
        sb.AppendLine($"pRSA = {rsa.P};");
        sb.AppendLine($"qRSA = {rsa.Q};");
        sb.AppendLine("nRSA = pRSA * qRSA;");
        sb.AppendLine("nBits = Length[IntegerDigits[nRSA, 2]];");
        sb.AppendLine("Print[\"RSA modulus n bit length = \", nBits]; (* >= 3072 *)");
        sb.AppendLine("phiRSA = (pRSA - 1) * (qRSA - 1);");
        sb.AppendLine($"eRSA = {rsa.E}; (* GCD[eRSA, phiRSA] == 1 *)");
        sb.AppendLine("dRSA = ModularInverse[eRSA, phiRSA];");
        sb.AppendLine();
        sb.AppendLine("(* Signing: S = hMD2^d mod n *)");
        sb.AppendLine("S = PowerMod[hMD2, dRSA, nRSA];");
        sb.AppendLine("(* Verification: hPrime = S^e mod n == Mod[hMD2, n] *)");
        sb.AppendLine("hPrime = PowerMod[S, eRSA, nRSA];");
        sb.AppendLine("rsaValid = (hPrime === Mod[hMD2, nRSA]);");
        sb.AppendLine("Print[\"RSA Signature Valid? \", rsaValid];");
        sb.AppendLine();
        sb.AppendLine("(* ========================================================================= *)");
        sb.AppendLine("(* TASK 3: ELGAMAL DIGITAL SIGNATURE (2048-bit p, g = 2) WITH MD5            *)");
        sb.AppendLine("(* ========================================================================= *)");
        sb.AppendLine("hMD5Hex = Hash[m, \"MD5\", \"HexString\"];");
        sb.AppendLine("hMD5 = FromDigits[hMD5Hex, 16];");
        sb.AppendLine($"(* Expected MD5 hex: {elgamal.Digest.Hex} *)");
        sb.AppendLine($"(* Expected MD5 dec: {elgamal.Digest.DecimalValue} *)");
        sb.AppendLine();
        sb.AppendLine($"pElGamal = {elgamal.P};");
        sb.AppendLine($"gElGamal = {elgamal.G};");
        sb.AppendLine("Print[\"ElGamal prime p bit length = \", Length[IntegerDigits[pElGamal, 2]]];");
        sb.AppendLine();
        sb.AppendLine("(* Secret key x and public key y = g^x mod p *)");
        sb.AppendLine("(* Fresh interactive generation: x = RandomInteger[{2, pElGamal - 2}]; *)");
        sb.AppendLine($"xElGamal = {elgamal.X};");
        sb.AppendLine("yElGamal = PowerMod[gElGamal, xElGamal, pElGamal];");
        sb.AppendLine();
        sb.AppendLine("(* Ephemeral key k coprime to p - 1 *)");
        sb.AppendLine("(* Fresh interactive generation: While[GCD[k = RandomInteger[{2, pElGamal - 2}], pElGamal - 1] != 1]; *)");
        sb.AppendLine($"kElGamal = {elgamal.K};");
        sb.AppendLine("rElGamal = PowerMod[gElGamal, kElGamal, pElGamal];");
        sb.AppendLine("kInv = ModularInverse[kElGamal, pElGamal - 1];");
        sb.AppendLine("sElGamal = Mod[(hMD5 - xElGamal * rElGamal) * kInv, pElGamal - 1];");
        sb.AppendLine();
        sb.AppendLine("(* Verification: g^h mod p == (y^r * r^s) mod p *)");
        sb.AppendLine("lhs = PowerMod[gElGamal, hMD5, pElGamal];");
        sb.AppendLine("rhs = Mod[PowerMod[yElGamal, rElGamal, pElGamal] * PowerMod[rElGamal, sElGamal, pElGamal], pElGamal];");
        sb.AppendLine("elGamalValid = (0 < rElGamal < pElGamal) && (0 < sElGamal < pElGamal - 1) && (lhs === rhs);");
        sb.AppendLine("Print[\"ElGamal Signature Valid? \", elGamalValid];");

        File.WriteAllText(path, sb.ToString(), new UTF8Encoding(encoderShouldEmitUTF8Identifier: false));
    }
}
