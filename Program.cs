using ConsoleAppFramework;
using Spectre.Console;
using Microsoft.Extensions.DependencyInjection;

var app = ConsoleApp.Create();

// Configure services (Dependency Injection)
app.ConfigureServices(services =>
{
    // Add your services here if needed
    services.AddSingleton<IGreetingService, GreetingService>();
});

// Add commands
app.Add<GreetCommand>("greet");
app.Add<InfoCommand>("info");
app.Add<ListCommand>("list");
app.Add<ProgressCommand>("progress");
app.Add<TableCommand>("table");

await app.RunAsync(args);

// ============================================================================
// COMMANDS
// ============================================================================

/// <summary>
/// Greet someone with a fancy table
/// </summary>
public class GreetCommand(IGreetingService greetingService)
{
    /// <param name="name">The name to greet</param>
    /// <param name="count">Number of times to greet</param>
    public void Run(string name = "World", int count = 1)
    {
        var table = new Table()
            .Border(TableBorder.Rounded)
            .AddColumn(new TableColumn("[bold yellow]Property[/]").Centered())
            .AddColumn(new TableColumn("[bold cyan]Value[/]").Centered());

        table.AddRow("Name", $"[green]{name}[/]");
        table.AddRow("Count", $"[blue]{count}[/]");
        table.AddRow("Timestamp", $"[grey]{DateTime.Now:yyyy-MM-dd HH:mm:ss}[/]");
        table.AddRow("Service", $"[magenta]{greetingService.GetGreetingType()}[/]");

        AnsiConsole.Write(table);
        AnsiConsole.MarkupLine("");

        for (int i = 0; i < count; i++)
        {
            var greeting = greetingService.GetGreeting(name);
            AnsiConsole.MarkupLine($"[bold green]{greeting}[/] [grey](#{i + 1})[/]");
        }
    }
}

/// <summary>
/// Display system information
/// </summary>
public class InfoCommand
{
    public void Run()
    {
        var panel = new Panel(
            new Markup(
                $"[bold]System Information[/]\n\n" +
                $"[yellow]OS:[/] {Environment.OSVersion}\n" +
                $"[yellow]Runtime:[/] {Environment.Version}\n" +
                $"[yellow]Machine:[/] {Environment.MachineName}\n" +
                $"[yellow]User:[/] {Environment.UserName}\n" +
                $"[yellow]64-bit:[/] {Environment.Is64BitOperatingSystem}\n" +
                $"[yellow]Processors:[/] {Environment.ProcessorCount}\n" +
                $"[yellow]Working Set:[/] {Environment.WorkingSet / 1024 / 1024} MB"
            )
        )
        .Border(BoxBorder.Double)
        .BorderColor(Color.Cyan1)
        .Header("[bold cyan]📊 System Info[/]");

        AnsiConsole.Write(panel);
    }
}

/// <summary>
/// Display a list of items
/// </summary>
public class ListCommand
{
    /// <param name="items">Items to display</param>
    /// <param name="color">Color for the list (default: cyan)</param>
    public void Run(string[]? items = null, string color = "cyan")
    {
        items ??= new[] { "Apple", "Banana", "Cherry", "Date", "Elderberry" };

        var rule = new Rule($"[bold yellow]📋 Item List ({items.Length} items)[/]")
        {
            Justification = Justify.Left
        };
        AnsiConsole.Write(rule);
        AnsiConsole.MarkupLine("");

        foreach (var item in items)
        {
            AnsiConsole.MarkupLine($"[{color}]•[/] [white]{item}[/]");
        }
    }
}

/// <summary>
/// Show a progress bar demo
/// </summary>
public class ProgressCommand
{
    /// <param name="duration">Duration in seconds</param>
    /// <param name="tasks">Number of tasks to simulate</param>
    public async Task RunAsync(int duration = 3, int tasks = 3)
    {
        await AnsiConsole.Progress()
            .Columns(
                new TaskDescriptionColumn(),
                new ProgressBarColumn(),
                new PercentageColumn(),
                new RemainingTimeColumn(),
                new SpinnerColumn()
            )
            .StartAsync(async ctx =>
            {
                var taskList = new List<ProgressTask>();
                var taskNames = new[] { "Processing files", "Downloading data", "Building cache", "Compiling code", "Running tests" };

                for (int i = 0; i < tasks; i++)
                {
                    var color = i switch
                    {
                        0 => "green",
                        1 => "yellow",
                        2 => "cyan",
                        3 => "magenta",
                        _ => "blue"
                    };
                    var taskName = i < taskNames.Length ? taskNames[i] : $"Task {i + 1}";
                    taskList.Add(ctx.AddTask($"[{color}]{taskName}[/]"));
                }

                var steps = duration * 10;
                for (int i = 0; i < steps; i++)
                {
                    await Task.Delay(100);
                    
                    for (int t = 0; t < taskList.Count; t++)
                    {
                        // Stagger task starts
                        if (i > (steps / taskList.Count) * t)
                        {
                            taskList[t].Increment(100.0 / steps);
                        }
                    }
                }
            });

        AnsiConsole.MarkupLine("[bold green]✓ All tasks completed![/]");
    }
}

/// <summary>
/// Display a data table with sample data
/// </summary>
public class TableCommand
{
    /// <param name="rows">Number of rows to generate</param>
    public void Run(int rows = 5)
    {
        var table = new Table()
            .Border(TableBorder.Rounded)
            .BorderColor(Color.Blue)
            .AddColumn(new TableColumn("[bold]ID[/]").Centered())
            .AddColumn(new TableColumn("[bold]Name[/]"))
            .AddColumn(new TableColumn("[bold]Status[/]").Centered())
            .AddColumn(new TableColumn("[bold]Score[/]").RightAligned());

        var names = new[] { "Alice", "Bob", "Charlie", "Diana", "Eve", "Frank", "Grace", "Henry" };
        var statuses = new[] { "[green]Active[/]", "[yellow]Pending[/]", "[red]Inactive[/]", "[blue]Review[/]" };
        var random = new Random();

        for (int i = 0; i < rows; i++)
        {
            var id = (i + 1).ToString();
            var name = names[i % names.Length];
            var status = statuses[random.Next(statuses.Length)];
            var score = random.Next(0, 100).ToString();

            table.AddRow(id, name, status, score);
        }

        var panel = new Panel(table)
            .Header("[bold yellow]📊 Data Table[/]")
            .BorderColor(Color.Yellow);

        AnsiConsole.Write(panel);
    }
}

// ============================================================================
// SERVICES
// ============================================================================

public interface IGreetingService
{
    string GetGreeting(string name);
    string GetGreetingType();
}

public class GreetingService : IGreetingService
{
    private readonly string[] _greetings = new[]
    {
        "Hello, {0}!",
        "Hi there, {0}!",
        "Greetings, {0}!",
        "Welcome, {0}!",
        "Hey, {0}!"
    };

    private int _index = 0;

    public string GetGreeting(string name)
    {
        var greeting = string.Format(_greetings[_index % _greetings.Length], name);
        _index++;
        return greeting;
    }

    public string GetGreetingType()
    {
        return "Dynamic Greeting Service v1.0";
    }
}