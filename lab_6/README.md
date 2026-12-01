# Laboratory Work No. 6: Hash Functions & Digital Signatures

**Author:** Vitalie Vasilean (`FAF-241`)  
**Order Number ($k$):** `26` $\implies i = (26 \bmod 24) + 1 = 3$  
- **Task 2 (RSA Signature, $n \ge 3072$ bits):** **MD2**  
- **Task 3 (ElGamal Signature, 2048-bit $p$, $g = 2$):** **MD5**

---

## Directory Structure

```text
lab_6/
├── HashAndDigitalSignatures/     # C# (.NET 10.0) implementation & CLI suite
│   ├── Models/CryptoModels.cs
│   ├── Services/
│   │   ├── MathUtils.cs          # CSPRNG, Miller-Rabin, Extended GCD, ModInverse
│   │   ├── Md2Hasher.cs          # RFC 1319 MD2 implementation + test vectors
│   │   ├── Md5Hasher.cs          # MD5 digest & BigInteger conversion
│   │   ├── RsaSignatureService.cs
│   │   ├── ElGamalSignatureService.cs
│   │   └── ArtifactExporter.cs
│   ├── UI/
│   │   ├── ConsoleMenu.cs
│   │   └── DisplayFormatter.cs
│   └── Program.cs
├── data/message.txt              # Recovered Lab 2 plaintext message m (Variant 23)
├── output/
│   ├── lab6_results.json         # Exact exported keys, digests, and signatures
│   └── console_session.txt       # Recorded execution output
├── scripts/
│   └── verify_cross_check.py     # Independent Python verification script
├── wolfram/
│   ├── lab6_solution.wl          # Complete Wolfram Mathematica script
│   └── wolframalpha_queries.md   # Wolfram|Alpha web query guide
└── report/
    ├── report.tex                # LaTeX report source
    └── report.pdf                # Compiled PDF report
```

## Build & Run

```powershell
# Build and run the C# (.NET 10.0) suite non-interactively (generates JSON & .wl)
dotnet build lab_6/HashAndDigitalSignatures/HashAndDigitalSignatures.csproj
dotnet run --project lab_6/HashAndDigitalSignatures/HashAndDigitalSignatures.csproj -- --run-all

# Launch interactive menu
dotnet run --project lab_6/HashAndDigitalSignatures/HashAndDigitalSignatures.csproj

# Run independent Python cross-verification
python lab_6/scripts/verify_cross_check.py
```
