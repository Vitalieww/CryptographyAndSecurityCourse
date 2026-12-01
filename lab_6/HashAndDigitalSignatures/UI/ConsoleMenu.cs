using System.Text;
using HashAndDigitalSignatures.Models;
using HashAndDigitalSignatures.Services;

namespace HashAndDigitalSignatures.UI;

/// <summary>
/// Interactive menu and automated runner for Lab 6 (Hash Functions & Digital Signatures).
/// </summary>
public sealed class ConsoleMenu
{
    private readonly string _labRoot;
    private readonly string _messagePath;
    private readonly string _messageText;
    private readonly byte[] _messageBytes;
    private readonly byte[] _tamperedBytes;

    private RsaSignatureResult? _lastRsa;
    private ElGamalSignatureResult? _lastElGamal;

    public ConsoleMenu(string labRoot)
    {
        _labRoot = labRoot;
        _messagePath = Path.Combine(labRoot, "data", "message.txt");
        _messageText = File.ReadAllText(_messagePath, Encoding.UTF8);
        _messageBytes = Encoding.UTF8.GetBytes(_messageText);

        // Minimal 1-character alteration to demonstrate Avalanche Effect & tamper detection
        string tamperedText = _messageText.Replace("Friedman did", "Friedman Did");
        _tamperedBytes = Encoding.UTF8.GetBytes(tamperedText);
    }

    public void RunAllAndExport()
    {
        RunRfc1319Check();
        Console.WriteLine();

        _lastRsa = RsaSignatureService.Execute(_messageBytes, _tamperedBytes, modulusBits: 3072);
        DisplayFormatter.PrintRsaResult(_lastRsa);
        Console.WriteLine();

        _lastElGamal = ElGamalSignatureService.Execute(_messageBytes, _tamperedBytes);
        DisplayFormatter.PrintElGamalResult(_lastElGamal);
        Console.WriteLine();

        ExportArtifacts();
    }

    public void Display()
    {
        while (true)
        {
            DisplayFormatter.PrintHeader("LABORATORY WORK NO. 6 - HASH FUNCTIONS & DIGITAL SIGNATURES");
            Console.WriteLine($"Student        : Vitalie Vasilean (FAF-241, Order k = 26 -> i = 3)");
            Console.WriteLine($"Message Source : {_messagePath}");
            Console.WriteLine($"Message Size   : {_messageText.Length} chars / {_messageBytes.Length} UTF-8 bytes\n");
            Console.WriteLine("Choose an option:");
            Console.WriteLine("  1. Verify RFC 1319 MD2 Test Vectors & Compute MD2 / MD5 Digests");
            Console.WriteLine("  2. Task 2: Execute RSA (>= 3072-bit) KeyGen, Signing & Verification (MD2)");
            Console.WriteLine("  3. Task 3: Execute ElGamal (2048-bit p, g=2) KeyGen, Signing & Verification (MD5)");
            Console.WriteLine("  4. Run Complete Suite & Export JSON + Wolfram Mathematica Script");
            Console.WriteLine("  5. Exit");
            Console.Write("\nEnter choice (1-5): ");

            string? choice = Console.ReadLine()?.Trim();
            Console.WriteLine();

            switch (choice)
            {
                case "1":
                    RunRfc1319Check();
                    DisplayFormatter.PrintSubHeader("Message m Digests");
                    DisplayFormatter.PrintDigest(Md2Hasher.ComputeDigest(_messageBytes), "Task 2 - MD2");
                    DisplayFormatter.PrintDigest(Md5Hasher.ComputeDigest(_messageBytes), "Task 3 - MD5");
                    break;
                case "2":
                    _lastRsa = RsaSignatureService.Execute(_messageBytes, _tamperedBytes, modulusBits: 3072);
                    DisplayFormatter.PrintRsaResult(_lastRsa);
                    break;
                case "3":
                    _lastElGamal = ElGamalSignatureService.Execute(_messageBytes, _tamperedBytes);
                    DisplayFormatter.PrintElGamalResult(_lastElGamal);
                    break;
                case "4":
                    RunAllAndExport();
                    break;
                case "5":
                    return;
                default:
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("Invalid option. Please select 1-5.");
                    Console.ResetColor();
                    break;
            }

            Console.WriteLine("\nPress Enter to return to main menu...");
            Console.ReadLine();
        }
    }

    private static void RunRfc1319Check()
    {
        DisplayFormatter.PrintHeader("MD2 (RFC 1319) SELF-VERIFICATION");
        var (allPassed, details) = Md2Hasher.VerifyRfc1319TestVectors();
        foreach (var (label, expected, actual, passed) in details)
        {
            Console.WriteLine($"  {(passed ? "[PASS]" : "[FAIL]")} {label,-18} -> {actual}");
        }
        Console.WriteLine($"Overall RFC 1319 Status: {(allPassed ? "ALL 7 VECTORS PASSED" : "FAILED")}");
    }

    private void ExportArtifacts()
    {
        if (_lastRsa is null || _lastElGamal is null) return;

        string jsonPath = Path.Combine(_labRoot, "output", "lab6_results.json");
        string wlPath = Path.Combine(_labRoot, "wolfram", "lab6_solution.wl");

        ArtifactExporter.ExportResultsJson(
            jsonPath,
            "data/message.txt",
            _messageText.Length,
            _messageBytes.Length,
            _lastRsa,
            _lastElGamal);

        ArtifactExporter.ExportWolframScript(wlPath, _messageText, _lastRsa, _lastElGamal);

        DisplayFormatter.PrintSubHeader("Exported Artifacts");
        Console.WriteLine($"  JSON Verification Data : {jsonPath}");
        Console.WriteLine($"  Wolfram Language File  : {wlPath}");
    }
}
