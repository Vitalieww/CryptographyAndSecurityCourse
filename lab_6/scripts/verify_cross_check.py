"""Independent Python cross-verification for Lab 6 (MD2, MD5, RSA-3072, ElGamal-2048)."""

import hashlib
import json
import math
import pathlib
import secrets

ASSIGNED_P_ELGAMAL = int(
    "323170060713110073001535134778251633624880571334890751745884"
    "34139269806834136210002792056362640164685458556357935330816928"
    "82902308057347262527355474246124574102620252791657297286270630"
    "03252634282131457669314142236542209411113486299916574782680342"
    "30553086349050635557712219187890332729569696129743856241741236"
    "23722519734640269185579776797682301462539793305801522685873076"
    "11975324364674758554607150438968449403661304976978128542959586"
    "59597567051283852132784468522925504568272879113720098931873959"
    "14337417583782600027803497319855206060753323412260325468408812"
    "0031105907484281003994966956119696956248629032338072839127039"
)

MD2_S = [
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
    49, 68, 80, 180, 143, 237, 31, 26, 219, 153, 141, 51, 159, 17, 131, 20,
]


def md2_bytes(data: bytes) -> bytes:
    pad_len = 16 - (len(data) % 16)
    padded = bytearray(data) + bytearray([pad_len] * pad_len)
    C = [0] * 16
    L = 0
    for i in range(0, len(padded), 16):
        for j in range(16):
            C[j] ^= MD2_S[padded[i + j] ^ L]
            L = C[j]
    padded.extend(C)
    X = [0] * 48
    for i in range(0, len(padded), 16):
        for j in range(16):
            X[16 + j] = padded[i + j]
            X[32 + j] = X[16 + j] ^ X[j]
        t = 0
        for j in range(18):
            for k in range(48):
                t = X[k] ^ MD2_S[t]
                X[k] = t
            t = (t + j) & 0xFF
    return bytes(X[:16])


def is_probable_prime(n: int, rounds: int = 40) -> bool:
    if n < 2:
        return False
    for p in (2, 3, 5, 7, 11, 13, 17, 19, 23, 29, 31, 37):
        if n == p:
            return True
        if n % p == 0:
            return False
    r, d = 0, n - 1
    while d % 2 == 0:
        r += 1
        d //= 2
    for _ in range(rounds):
        a = secrets.randbelow(n - 3) + 2
        x = pow(a, d, n)
        if x in (1, n - 1):
            continue
        for _ in range(r - 1):
            x = pow(x, 2, n)
            if x == n - 1:
                break
        else:
            return False
    return True


def main() -> None:
    lab_root = pathlib.Path(__file__).resolve().parent.parent
    msg_bytes = (lab_root / "data" / "message.txt").read_bytes()
    results = json.loads((lab_root / "output" / "lab6_results.json").read_text(encoding="utf-8-sig"))

    # 1. Cross-check digests
    py_md2_hex = md2_bytes(msg_bytes).hex()
    py_md2_dec = int(py_md2_hex, 16)
    py_md5_hex = hashlib.md5(msg_bytes).hexdigest()
    py_md5_dec = int(py_md5_hex, 16)

    rsa = results["task2_rsa"]
    assert rsa["hashHex"] == py_md2_hex, "MD2 hex mismatch"
    assert int(rsa["hashDec"]) == py_md2_dec, "MD2 dec mismatch"

    eg = results["task3_elgamal"]
    assert eg["hashHex"] == py_md5_hex, "MD5 hex mismatch"
    assert int(eg["hashDec"]) == py_md5_dec, "MD5 dec mismatch"

    # 2. Cross-check RSA-3072
    p_rsa = int(rsa["p"])
    q_rsa = int(rsa["q"])
    n_rsa = int(rsa["n"])
    phi_rsa = int(rsa["phi"])
    e_rsa = int(rsa["e"])
    d_rsa = int(rsa["d"])
    sig_rsa = int(rsa["signature"])

    assert is_probable_prime(p_rsa) and is_probable_prime(q_rsa), "RSA factors not prime"
    assert n_rsa == p_rsa * q_rsa and n_rsa.bit_length() >= 3072, "RSA modulus < 3072 bits"
    assert phi_rsa == (p_rsa - 1) * (q_rsa - 1)
    assert math.gcd(e_rsa, phi_rsa) == 1 and (e_rsa * d_rsa) % phi_rsa == 1
    assert pow(py_md2_dec, d_rsa, n_rsa) == sig_rsa
    assert pow(sig_rsa, e_rsa, n_rsa) == py_md2_dec % n_rsa
    assert rsa["isValid"] is True and rsa["tamperedIsValid"] is False

    # 3. Cross-check ElGamal-2048
    p_eg = int(eg["p"])
    g_eg = int(eg["g"])
    x_eg = int(eg["x"])
    y_eg = int(eg["y"])
    k_eg = int(eg["k"])
    r_eg = int(eg["r"])
    s_eg = int(eg["s"])

    assert p_eg == ASSIGNED_P_ELGAMAL and p_eg.bit_length() == 2048
    assert is_probable_prime(p_eg)
    assert g_eg == 2
    assert pow(g_eg, x_eg, p_eg) == y_eg
    assert math.gcd(k_eg, p_eg - 1) == 1
    assert pow(g_eg, k_eg, p_eg) == r_eg
    assert ((py_md5_dec - x_eg * r_eg) * pow(k_eg, -1, p_eg - 1)) % (p_eg - 1) == s_eg
    lhs = pow(g_eg, py_md5_dec, p_eg)
    rhs = (pow(y_eg, r_eg, p_eg) * pow(r_eg, s_eg, p_eg)) % p_eg
    assert lhs == rhs == int(eg["lhs"]) == int(eg["rhs"])
    assert eg["isValid"] is True and eg["tamperedIsValid"] is False

    print("[CROSS-CHECK PASSED] Independent Python verification matches C# results 100%!")
    print(f"  RSA modulus bit length     : {n_rsa.bit_length()} bits")
    print(f"  ElGamal prime bit length   : {p_eg.bit_length()} bits")
    print(f"  MD2(m)  hex / dec          : {py_md2_hex} / {py_md2_dec}")
    print(f"  MD5(m)  hex / dec          : {py_md5_hex} / {py_md5_dec}")


if __name__ == "__main__":
    main()
