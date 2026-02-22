using Spectre.Console;
using System.Text;

namespace SpectreConsoleDemo.BuildDisplay;

public class BuildDisplay
{
    public BuildDisplay()
    {
        
    }

    public static void Start()
    {
        Console.OutputEncoding = Encoding.UTF8;
        var fileName = nameof(BuildDisplay) + ".cs";
        Console.WriteLine(Console.OutputEncoding);
        Console.WriteLine(Console.InputEncoding);
        //AnsiConsole.Markup("[green]✓ Build completed successfully[/]");
        AnsiConsole.MarkupLineInterpolated($"[#FFA500]⚠[/] [yellow]3 warnings[/] in {fileName}");
        AnsiConsole.MarkupLineInterpolated($"[bold red]✗ Error:[/] Missing dependency '{fileName}'");
        AnsiConsole.MarkupLine("  → See: [link=https://docs.example.com/dependencies]documentation[/]");
    }
}
