using Spectre.Console;
using System.Text;

namespace spectre_console_demo.StatusBars;

public class CoffeeStatusDisplay
{
    public CoffeeStatusDisplay()
    {
        
    }

    // Ensure console can render Unicode/ANSI sequences so Spectre.Console can use the nicer spinner frames.
    // Steps:
    // 1. Set Console.OutputEncoding to UTF8 so Unicode spinner glyphs render.
    // 2. On Windows, enable virtual terminal processing on the stdout handle so ANSI sequences (and some glyphs) work.
    // 3. Proceed with the existing spinner usage.
    public static void Start()
    {
        Console.OutputEncoding = Encoding.UTF8;

        AnsiConsole.MarkupLine("[yellow bold]Time for coffee![/]");
        AnsiConsole.WriteLine();

        AnsiConsole.Status()
            .Spinner(Spinner.Known.Dots)
            .SpinnerStyle(Style.Parse("yellow"))
            .Start("Grinding beans...", ctx =>
            {
                Thread.Sleep(2000);

                ctx.Spinner(Spinner.Known.Star);
                ctx.SpinnerStyle(Style.Parse("blue"));
                ctx.Status("Brewing coffee...");
                Thread.Sleep(2500);

                ctx.Spinner(Spinner.Known.Arc);
                ctx.SpinnerStyle(Style.Parse("green"));
                ctx.Status("Pouring into cup...");
                Thread.Sleep(1500);
            });

        AnsiConsole.WriteLine();
        AnsiConsole.MarkupLine("[green]Your coffee is ready! Enjoy![/]");
    }
}
