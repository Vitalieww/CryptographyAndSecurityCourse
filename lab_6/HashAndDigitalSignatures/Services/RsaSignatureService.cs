using System.Numerics;
using HashAndDigitalSignatures.Models;

namespace HashAndDigitalSignatures.Services;

/// <summary>
/// Task 2: RSA Digital Signature (>= 3072-bit modulus) using MD2 digest.
/// </summary>
public static class RsaSignatureService
{
    public static readonly BigInteger DefaultPublicExponent = 65537;

    public static (BigInteger P, BigInteger Q, BigInteger N, BigInteger Phi, BigInteger E, BigInteger D)
        GenerateKeyPair(int modulusBits = 3072)
    {
        if (modulusBits < 3072)
            throw new ArgumentOutOfRangeException(nameof(modulusBits), "Modulus must be at least 3072 bits.");

        int primeBits = modulusBits / 2;
        BigInteger e = DefaultPublicExponent;

        while (true)
        {
            BigInteger p = MathUtils.GenerateProbablePrime(primeBits);
            BigInteger q = MathUtils.GenerateProbablePrime(modulusBits - primeBits);
            if (p == q) continue;

            BigInteger n = p * q;
            if (n.GetBitLength() < modulusBits) continue;

            BigInteger phi = (p - BigInteger.One) * (q - BigInteger.One);
            if (BigInteger.GreatestCommonDivisor(e, phi) != BigInteger.One) continue;

            BigInteger d = MathUtils.ModInverse(e, phi);
            return (p, q, n, phi, e, d);
        }
    }

    public static RsaSignatureResult Execute(byte[] messageBytes, byte[] tamperedBytes, int modulusBits = 3072)
    {
        var (p, q, n, phi, e, d) = GenerateKeyPair(modulusBits);
        return ExecuteWithKeys(p, q, n, phi, e, d, messageBytes, tamperedBytes);
    }

    public static RsaSignatureResult ExecuteWithKeys(
        BigInteger p,
        BigInteger q,
        BigInteger n,
        BigInteger phi,
        BigInteger e,
        BigInteger d,
        byte[] messageBytes,
        byte[] tamperedBytes)
    {
        HashDigest digest = Md2Hasher.ComputeDigest(messageBytes);

        // Sign: S = h^d mod n
        BigInteger signature = BigInteger.ModPow(digest.DecimalValue, d, n);

        // Verify original: h' = S^e mod n == h mod n
        BigInteger recovered = BigInteger.ModPow(signature, e, n);
        bool isValid = recovered == (digest.DecimalValue % n);

        // Tamper check
        HashDigest tamperedDigest = Md2Hasher.ComputeDigest(tamperedBytes);
        bool tamperedIsValid = recovered == (tamperedDigest.DecimalValue % n);

        return new RsaSignatureResult(
            p, q, n, phi, e, d,
            digest, signature, recovered, isValid,
            tamperedDigest, tamperedIsValid);
    }
}
