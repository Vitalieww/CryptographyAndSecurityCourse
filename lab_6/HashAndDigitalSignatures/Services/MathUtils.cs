using System.Numerics;
using System.Security.Cryptography;

namespace HashAndDigitalSignatures.Services;

/// <summary>
/// Provides arbitrary-precision modular arithmetic, primality testing, and CSPRNG utilities.
/// </summary>
public static class MathUtils
{
    private static readonly int[] SmallPrimes =
    [
        2, 3, 5, 7, 11, 13, 17, 19, 23, 29, 31, 37,
        41, 43, 47, 53, 59, 61, 67, 71, 73, 79, 83, 89, 97
    ];

    /// <summary>
    /// Converts a big-endian byte array into a non-negative BigInteger.
    /// </summary>
    public static BigInteger FromUnsignedBigEndian(byte[] bytes) =>
        new(bytes, isUnsigned: true, isBigEndian: true);

    /// <summary>
    /// Computes (gcd, x, y) such that a*x + b*y = gcd(a, b).
    /// </summary>
    public static (BigInteger Gcd, BigInteger X, BigInteger Y) ExtendedGcd(BigInteger a, BigInteger b)
    {
        BigInteger oldR = a, r = b;
        BigInteger oldS = BigInteger.One, s = BigInteger.Zero;
        BigInteger oldT = BigInteger.Zero, t = BigInteger.One;

        while (r != BigInteger.Zero)
        {
            BigInteger quotient = oldR / r;
            (oldR, r) = (r, oldR - quotient * r);
            (oldS, s) = (s, oldS - quotient * s);
            (oldT, t) = (t, oldT - quotient * t);
        }

        return (oldR, oldS, oldT);
    }

    /// <summary>
    /// Computes the modular multiplicative inverse a^(-1) mod m.
    /// </summary>
    public static BigInteger ModInverse(BigInteger a, BigInteger m)
    {
        BigInteger normalized = ((a % m) + m) % m;
        var (gcd, x, _) = ExtendedGcd(normalized, m);
        if (gcd != BigInteger.One)
        {
            throw new ArithmeticException("Modular inverse does not exist because gcd(a, m) != 1.");
        }

        return ((x % m) + m) % m;
    }

    /// <summary>
    /// Generates a cryptographically secure random integer in [minInclusive, maxInclusive].
    /// </summary>
    public static BigInteger RandomInRange(BigInteger minInclusive, BigInteger maxInclusive)
    {
        if (minInclusive > maxInclusive)
            throw new ArgumentException("minInclusive must not exceed maxInclusive.");
        if (minInclusive == maxInclusive)
            return minInclusive;

        BigInteger range = maxInclusive - minInclusive + BigInteger.One;
        int byteCount = range.GetByteCount(isUnsigned: true);
        byte[] buffer = new byte[byteCount];
        BigInteger bitMask = (BigInteger.One << (int)range.GetBitLength()) - BigInteger.One;

        while (true)
        {
            RandomNumberGenerator.Fill(buffer);
            BigInteger candidate = FromUnsignedBigEndian(buffer) & bitMask;
            if (candidate < range)
            {
                return minInclusive + candidate;
            }
        }
    }

    /// <summary>
    /// Runs small-prime trial division followed by Miller-Rabin probabilistic primality testing.
    /// </summary>
    public static bool IsProbablePrime(BigInteger n, int rounds = 40)
    {
        if (n < 2) return false;
        foreach (int p in SmallPrimes)
        {
            if (n == p) return true;
            if (n % p == 0) return false;
        }

        BigInteger d = n - BigInteger.One;
        int s = 0;
        while ((d & BigInteger.One) == BigInteger.Zero)
        {
            d >>= 1;
            s++;
        }

        for (int i = 0; i < rounds; i++)
        {
            BigInteger a = RandomInRange(2, n - 2);
            BigInteger x = BigInteger.ModPow(a, d, n);
            if (x == BigInteger.One || x == n - BigInteger.One)
                continue;

            bool composite = true;
            for (int r = 1; r < s; r++)
            {
                x = BigInteger.ModPow(x, 2, n);
                if (x == n - BigInteger.One)
                {
                    composite = false;
                    break;
                }
            }

            if (composite) return false;
        }

        return true;
    }

    /// <summary>
    /// Generates a probable prime of exact bit length with the two highest bits set
    /// so that multiplying two (N/2)-bit primes guarantees an N-bit RSA modulus.
    /// </summary>
    public static BigInteger GenerateProbablePrime(int bits)
    {
        if (bits < 16)
            throw new ArgumentOutOfRangeException(nameof(bits));

        int byteCount = (bits + 7) / 8;
        int topBitOffset = (bits - 1) % 8;
        byte[] buffer = new byte[byteCount];

        while (true)
        {
            RandomNumberGenerator.Fill(buffer);

            // Mask excess top bits if bits is not a multiple of 8
            byte topMask = (byte)((1 << (topBitOffset + 1)) - 1);
            buffer[0] &= topMask;

            // Set MSB (bit bits-1) and second-MSB (bit bits-2)
            buffer[0] |= (byte)(1 << topBitOffset);
            if (topBitOffset > 0)
            {
                buffer[0] |= (byte)(1 << (topBitOffset - 1));
            }
            else
            {
                buffer[1] |= 0x80;
            }

            // Ensure odd candidate
            buffer[^1] |= 0x01;

            BigInteger candidate = FromUnsignedBigEndian(buffer);
            if (IsProbablePrime(candidate))
            {
                return candidate;
            }
        }
    }

    /// <summary>
    /// Generates a random integer k in [2, modulusMinusOne - 1] coprime to modulusMinusOne.
    /// </summary>
    public static BigInteger GenerateCoprimeRandom(BigInteger modulusMinusOne)
    {
        while (true)
        {
            BigInteger k = RandomInRange(2, modulusMinusOne - 1);
            if (BigInteger.GreatestCommonDivisor(k, modulusMinusOne) == BigInteger.One)
            {
                return k;
            }
        }
    }
}
