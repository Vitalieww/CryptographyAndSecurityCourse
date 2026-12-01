using System.Security.Cryptography;
using HashAndDigitalSignatures.Models;

namespace HashAndDigitalSignatures.Services;

/// <summary>
/// Computes MD5 digests (128-bit) with hexadecimal and unsigned decimal BigInteger representation.
/// </summary>
public static class Md5Hasher
{
    public static HashDigest ComputeDigest(byte[] input)
    {
        byte[] hash = MD5.HashData(input);
        string hex = Convert.ToHexStringLower(hash);
        var dec = MathUtils.FromUnsignedBigEndian(hash);
        return new HashDigest("MD5", hash, hex, dec, dec.GetBitLength());
    }
}
