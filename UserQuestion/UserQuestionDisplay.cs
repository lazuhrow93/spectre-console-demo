using Spectre.Console;
using System.Security.Cryptography.X509Certificates;

namespace spectre_console_demo.UserQuestion;

public class UserQuestionDisplay
{
    public UserQuestionDisplay()
    {

    }

    public static void Start()
    {
        Prompt();
    }

    public static void Prompt()
    {
        var name = AnsiConsole.Ask<string>("What is your [green]name[/]?");
        AnsiConsole.MarkupLineInterpolated($"Hello, [bold cyan]{name}[/]!");

        var size = AnsiConsole.Prompt(
             new SelectionPrompt<string>()
            .Title("What [green]size pizza[/] would you like?")
            .AddChoices("Small", "Medium", "Large", "Extra Large"));

        AnsiConsole.MarkupInterpolated($"You selected: [yellow]{size}[/]");

        var toppings = AnsiConsole.Prompt(
            new MultiSelectionPrompt<string>()
            .Title("Select your [green]toppings[/]:")
            .NotRequired()
            .AddChoices("Pepperoni",
                "Mushrooms",
                "Onions",
                "Sausage",
                "Bacon",
                "Extra cheese",
                "Black olives",
                "Green peppers",
                "Pineapple",
                "Spinach"));

        AnsiConsole.MarkupLineInterpolated($"You selected a {size} pizza with these toppings: {string.Join(",", toppings)}");


        var confirm = AnsiConsole.Confirm("Did we get that correct?");
        if (confirm)
        {
            AnsiConsole.MarkupLine("[green]Great![/]");
        }
        else
        {
            AnsiConsole.MarkupLine("[red]Let's try again.[/]");
            Prompt();
        }
    }
}
