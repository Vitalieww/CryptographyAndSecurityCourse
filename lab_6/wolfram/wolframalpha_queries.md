# Wolfram|Alpha & Wolfram Mathematica Guide (Lab 6)

**Student:** Vitalie Vasilean (Group `FAF-241`)  
**Order number:** $k = 26 \implies i = (26 \bmod 24) + 1 = 3$  
- **Task 2 (RSA, $n \ge 3072$ bits):** Algorithm #3 = **MD2**  
- **Task 3 (ElGamal, 2048-bit $p$, $g=2$):** Algorithm #3 = **MD5**

---

## 1. Hash Calculation & Hex-to-Decimal Conversion

For the 3,820-character plaintext message $m$ recovered in Lab 2 (`lab_6/data/message.txt`, 3,824 UTF-8 bytes):

| Task | Algorithm | Hexadecimal Digest (128-bit) | Decimal Digest ($h$) |
| :--- | :--- | :--- | :--- |
| Task 2 | **MD2** | `28149a10f6482f9954f4d32c5e9f4499` | `53276090603517473908959010049983726745` |
| Task 3 | **MD5** | `864a6a2b973a4fc16d608ac0c21a4ceb` | `178502934791742010219668816442838109419` |

### Wolfram|Alpha Web Queries
1. Convert MD2 hex to decimal:
   ```text
   0x28149a10f6482f9954f4d32c5e9f4499 in decimal
   ```
   *(Or in Wolfram Language: `FromDigits["28149a10f6482f9954f4d32c5e9f4499", 16]`)*
2. Convert MD5 hex to decimal:
   ```text
   0x864a6a2b973a4fc16d608ac0c21a4ceb in decimal
   ```
   *(Or in Wolfram Language: `FromDigits["864a6a2b973a4fc16d608ac0c21a4ceb", 16]`)*

> **Practical Note on Wolfram|Alpha Web Input Length:**  
> Because `wolframalpha.com` limits single-query URL length (~200–400 characters), computing the hash of the full 3,820-character message $m$ directly in the web search bar is truncated by the browser query limit. In **Wolfram Mathematica** (Desktop / Wolfram Cloud), `Hash[m, "MD2", "HexString"]` and `Hash[m, "MD5", "HexString"]` handle the full string natively (see `lab6_solution.wl`).

---

## 2. Task 2: RSA Digital Signature ($\ge 3072$ bits) in Wolfram

Using the Wolfram functions recommended in the Lab 6 specification:

```wolfram
(* 1. Generate two 1536-bit primes so that n = p * q has >= 3072 bits *)
p = RandomPrime[{2^1535 + 2^1534, 2^1536 - 1}];
q = RandomPrime[{2^1535 + 2^1534, 2^1536 - 1}];
n = p * q;
Length[IntegerDigits[n, 2]]   (* Verifies >= 3072 bits *)

(* 2. Compute totient and exponents *)
phi = (p - 1) * (q - 1);
e = 65537;                    (* Verify GCD[e, phi] == 1 *)
d = ModularInverse[e, phi];   (* Private exponent: e * d === 1 (mod phi) *)

(* 3. Sign MD2 decimal digest h *)
h = 53276090603517473908959010049983726745;
S = PowerMod[h, d, n];

(* 4. Validate signature *)
hPrime = PowerMod[S, e, n];
hPrime === Mod[h, n]          (* Returns True *)
```

For quick verification on `wolframalpha.com`, plug the exact values from `lab_6/output/lab6_results.json` into:
```text
PowerMod[S, 65537, n]
```
and confirm it equals `53276090603517473908959010049983726745`.

---

## 3. Task 3: ElGamal Digital Signature (2048-bit $p$, $g = 2$) in Wolfram

```wolfram
(* 1. Domain parameters from Lab 6 guide *)
p = 32317006071311007300153513477825163362488057133489075174588434139269806834136210002792056362640164685458556357935330816928829023080573472625273554742461245741026202527916572972862706300325263428213145766931414223654220941111348629991657478268034230553086349050635557712219187890332729569696129743856241741236237225197346402691855797767976823014625397933058015226858730761197532436467475855460715043896844940366130497697812854295958659597567051283852132784468522925504568272879113720098931873959143374175837826000278034973198552060607533234122603254684088120031105907484281003994966956119696956248629032338072839127039;
g = 2;
Length[IntegerDigits[p, 2]]   (* Verifies 2048 bits *)

(* 2. Key generation *)
x = RandomInteger[{2, p - 2}];
y = PowerMod[g, x, p];

(* 3. Sign MD5 decimal digest h *)
h = 178502934791742010219668816442838109419;
While[GCD[k = RandomInteger[{2, p - 2}], p - 1] != 1];
r = PowerMod[g, k, p];
kInv = ModularInverse[k, p - 1];
s = Mod[(h - x * r) * kInv, p - 1];

(* 4. Validate signature *)
lhs = PowerMod[g, h, p];
rhs = Mod[PowerMod[y, r, p] * PowerMod[r, s, p], p];
lhs === rhs                   (* Returns True *)
```
