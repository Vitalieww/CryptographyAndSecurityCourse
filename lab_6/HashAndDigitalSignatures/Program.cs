using System.Text;
using HashAndDigitalSignatures.UI;

namespace HashAndDigitalSignatures;

public static class Program
{
    public static int Main(string[] args)
    {
        Console.OutputEncoding = Encoding.UTF8;

        string? labRoot = FindLabRoot();
        if (labRoot is null)
        {
            Console.Error.WriteLine("Could not locate lab_6/data/message.txt relative to the current directory.");
            return 1;
        }

        var menu = new ConsoleMenu(labRoot);
        if (args.Contains("--run-all", StringComparer.OrdinalIgnoreCase))
        {
            menu.RunAllAndExport();
            return 0;
        }

        menu.Display();
        return 0;
    }

    private static string? FindLabRoot()
    {
        string[] candidates =
        [
            Directory.GetCurrentDirectory(),
            Path.GetFullPath(Path.Combine(Directory.GetCurrentDirectory(), "..")),
            Path.GetFullPath(Path.Combine(Directory.GetCurrentDirectory(), "lab_6")),
            AppContext.BaseDirectory,
            Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "..", "..", "..", ".."))
        ];

        foreach (string dir in candidates)
        {
            if (File.Exists(Path.Combine(dir, "data", "message.txt")))
            {
                return dir;
            }
        }

        return null;
    }
}
