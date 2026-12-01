using System.Text;
using HashAndDigitalSignatures.Models;

namespace HashAndDigitalSignatures.Services;

/// <summary>
/// RFC 1319 compliant implementation of the MD2 Message-Digest Algorithm (128-bit digest).
/// </summary>
public static class Md2Hasher
{
    private static readonly byte[] SBox =
    [
        41, 46, 67, 201, 162, 216, 124, 1, 61, 54, 84, 161, 236, 240, 6, 19,
        98, 167, 5, 243, 192, 199, 115, 140, 152, 147, 43, 217, 188, 76, 130, 202,
        30, 155, 87, 60, 253, 212, 224, 22, 103, 66, 111, 24, 138, 23, 229, 18,
        190, 78, 196, 214, 218, 158, 222, 73, 160, 251, 245, 142, 187, 47, 238, 122,
        169, 104, 121, 145, 21, 178, 7, 63, 148, 194, 16, 137, 11, 34, 95, 33,
        128, 127, 93, 154, 90, 144, 50, 39, 53, 62, 204, 231, 191, 247, 151, 3,
        255, 25, 48, 179, 72, 165, 181, 209, 215, 94, 146, 42, 172, 86, 170, 198,
        79, 184, 56, 210, 150, 164, 125, 182, 118, 252, 107, 226, 156, 116, 4, 241,
        69, 157, 112, 89, 100, 113, 135, 32, 134, 91, 207, 101, 230, 45, 168, 2,
        27, 96, 37, 173, 174, 176, 185, 246, 28, 70, 97, 105, 52, 64, 126, 15,
        85, 71, 163, 35, 221, 81, 175, 58, 195, 92, 249, 206, 186, 197, 234, 38,
        44, 83, 13, 110, 133, 40, 132, 9, 211, 223, 205, 244, 65, 129, 77, 82,
        106, 220, 55, 200, 108, 193, 171, 250, 36, 225, 123, 8, 12, 189, 177, 74,
        120, 136, 149, 139, 227, 99, 232, 109, 233, 203, 213, 254, 59, 0, 29, 57,
        242, 239, 183, 14, 102, 88, 208, 228, 166, 119, 114, 248, 235, 117, 75, 10,
        49, 68, 80, 180, 143, 237, 31, 26, 219, 153, 141, 51, 159, 17, 131, 20
    ];

    /// <summary>
    /// Computes the 16-byte MD2 digest of the given input buffer.
    /// </summary>
    public static byte[] ComputeBytes(byte[] input)
    {
        // Step 1: Append padding bytes so length becomes a multiple of 16
        int padLen = 16 - (input.Length % 16);
        byte[] padded = new byte[input.Length + padLen + 16];
        Array.Copy(input, padded, input.Length);
        for (int i = input.Length; i < input.Length + padLen; i++)
        {
            padded[i] = (byte)padLen;
        }

        // Step 2: Append 16-byte checksum over padded message
        int messageLen = input.Length + padLen;
        byte[] checksum = new byte[16];
        byte l = 0;
        for (int i = 0; i < messageLen; i += 16)
        {
            for (int j = 0; j < 16; j++)
            {
                byte c = padded[i + j];
                checksum[j] ^= SBox[c ^ l];
                l = checksum[j];
            }
        }
        Array.Copy(checksum, 0, padded, messageLen, 16);

        // Step 3 & 4: Initialize 48-byte state and process all 16-byte blocks
        byte[] x = new byte[48];
        for (int i = 0; i < padded.Length; i += 16)
        {
            for (int j = 0; j < 16; j++)
            {
                x[16 + j] = padded[i + j];
                x[32 + j] = (byte)(x[16 + j] ^ x[j]);
            }

            byte t = 0;
            for (int j = 0; j < 18; j++)
            {
                for (int k = 0; k < 48; k++)
                {
                    t = (byte)(x[k] ^ SBox[t]);
                    x[k] = t;
                }
                t = (byte)((t + j) & 0xFF);
            }
        }

        byte[] digest = new byte[16];
        Array.Copy(x, digest, 16);
        return digest;
    }

    public static HashDigest ComputeDigest(byte[] input)
    {
        byte[] hash = ComputeBytes(input);
        string hex = Convert.ToHexStringLower(hash);
        var dec = MathUtils.FromUnsignedBigEndian(hash);
        return new HashDigest("MD2", hash, hex, dec, dec.GetBitLength());
    }

    /// <summary>
    /// Verifies the implementation against all 7 official RFC 1319 test vectors.
    /// </summary>
    public static (bool AllPassed, List<(string Label, string Expected, string Actual, bool Passed)> Details)
        VerifyRfc1319TestVectors()
    {
        (string Label, string Input, string Expected)[] vectors =
        [
            ("\"\"", "", "8350e5a3e24c153df2275c9f80692773"),
            ("\"a\"", "a", "32ec01ec4a6dac72c0ab96fb34c0b5d1"),
            ("\"abc\"", "abc", "da853b0d3f88d99b30283a69e6ded6bb"),
            ("\"message digest\"", "message digest", "ab4f496bfb2a530b219ff33031fe06b0"),
            ("\"a..z\"", "abcdefghijklmnopqrstuvwxyz", "4e8ddff3650292ab5a4108c3aa47940b"),
            ("\"A..Z a..z 0..9\"", "ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz0123456789", "da33def2a42df13975352846c30338cd"),
            ("\"1234567890\" x8", "12345678901234567890123456789012345678901234567890123456789012345678901234567890", "d5976f79d83d3a0dc9806c3c66f3efd8")
        ];

        var details = new List<(string, string, string, bool)>(vectors.Length);
        bool allPassed = true;

        foreach (var (label, input, expected) in vectors)
        {
            string actual = Convert.ToHexStringLower(ComputeBytes(Encoding.ASCII.GetBytes(input)));
            bool passed = string.Equals(actual, expected, StringComparison.Ordinal);
            if (!passed) allPassed = false;
            details.Add((label, expected, actual, passed));
        }

        return (allPassed, details);
    }
}
