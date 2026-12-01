using System.Numerics;

namespace HashAndDigitalSignatures.Models;

public sealed record HashDigest(
    string Algorithm,
    byte[] Bytes,
    string Hex,
    BigInteger DecimalValue,
    long BitLength);

public sealed record RsaSignatureResult(
    BigInteger P,
    BigInteger Q,
    BigInteger N,
    BigInteger Phi,
    BigInteger E,
    BigInteger D,
    HashDigest Digest,
    BigInteger Signature,
    BigInteger RecoveredDigest,
    bool IsValid,
    HashDigest TamperedDigest,
    bool TamperedIsValid);

public sealed record ElGamalSignatureResult(
    BigInteger P,
    BigInteger G,
    BigInteger X,
    BigInteger Y,
    BigInteger K,
    BigInteger R,
    BigInteger S,
    HashDigest Digest,
    BigInteger VerificationLhs,
    BigInteger VerificationRhs,
    bool IsValid,
    HashDigest TamperedDigest,
    BigInteger TamperedLhs,
    bool TamperedIsValid);
