using Spectre.Console;
using System;

namespace spectre_console_demo.Custom;

public class CustomPills
{
    public CustomPills()
    {
        
    }

    public static void Start()
    {
        var table = new Table()
            .Border(TableBorder.Rounded)
            .AddColumn("Status")
            .AddColumn("Message");

        table.AddRow(new Pill("Success", PillType.Success), new Text("All systems operational"));
        table.AddRow(new Pill("Warning", PillType.Warning), new Text("High memory usage detected"));
        table.AddRow(new Pill("Error", PillType.Error), new Text("Database connection failed"));
        table.AddRow(new Pill("Info", PillType.Info), new Text("Scheduled maintenance at 2:00 AM"));

        AnsiConsole.Write(table);
    }
}
