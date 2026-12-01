using System.Numerics;
using HashAndDigitalSignatures.Models;

namespace HashAndDigitalSignatures.Services;

/// <summary>
/// Task 3: ElGamal Digital Signature using the assigned 2048-bit prime p, generator g = 2, and MD5 digest.
/// </summary>
public static class ElGamalSignatureService
{
    public const string AssignedPrimeDecimal =
        "323170060713110073001535134778251633624880571334890751745884" +
        "34139269806834136210002792056362640164685458556357935330816928" +
        "82902308057347262527355474246124574102620252791657297286270630" +
        "03252634282131457669314142236542209411113486299916574782680342" +
        "30553086349050635557712219187890332729569696129743856241741236" +
        "23722519734640269185579776797682301462539793305801522685873076" +
        "11975324364674758554607150438968449403661304976978128542959586" +
        "59597567051283852132784468522925504568272879113720098931873959" +
        "14337417583782600027803497319855206060753323412260325468408812" +
        "0031105907484281003994966956119696956248629032338072839127039";

    public static readonly BigInteger AssignedP = BigInteger.Parse(AssignedPrimeDecimal);
    public static readonly BigInteger AssignedG = 2;

    public static ElGamalSignatureResult Execute(byte[] messageBytes, byte[] tamperedBytes)
    {
        BigInteger p = AssignedP;
        BigInteger g = AssignedG;
        BigInteger pMinusOne = p - BigInteger.One;

        HashDigest digest = Md5Hasher.ComputeDigest(messageBytes);
        BigInteger h = digest.DecimalValue;

        // Key generation: secret x in [2, p - 2], public y = g^x mod p
        BigInteger x = MathUtils.RandomInRange(2, p - 2);
        BigInteger y = BigInteger.ModPow(g, x, p);

        // Signature generation: ephemeral k coprime to p - 1
        BigInteger k, r, s;
        while (true)
        {
            k = MathUtils.GenerateCoprimeRandom(pMinusOne);
            r = BigInteger.ModPow(g, k, p);
            BigInteger kInv = MathUtils.ModInverse(k, pMinusOne);
            s = ((h - x * r) % pMinusOne + pMinusOne) % pMinusOne;
            s = (s * kInv) % pMinusOne;
            if (s != BigInteger.Zero) break;
        }

        // Verification: g^h mod p == (y^r * r^s) mod p
        BigInteger lhs = BigInteger.ModPow(g, h, p);
        BigInteger yr = BigInteger.ModPow(y, r, p);
        BigInteger rs = BigInteger.ModPow(r, s, p);
        BigInteger rhs = (yr * rs) % p;
        bool isValid = r > BigInteger.Zero && r < p && s > BigInteger.Zero && s < pMinusOne && lhs == rhs;

        // Tamper check
        HashDigest tamperedDigest = Md5Hasher.ComputeDigest(tamperedBytes);
        BigInteger tamperedLhs = BigInteger.ModPow(g, tamperedDigest.DecimalValue, p);
        bool tamperedIsValid = tamperedLhs == rhs;

        return new ElGamalSignatureResult(
            p, g, x, y, k, r, s,
            digest, lhs, rhs, isValid,
            tamperedDigest, tamperedLhs, tamperedIsValid);
    }
}
