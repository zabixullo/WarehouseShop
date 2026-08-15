using WSS.App;
using WSS.Controller;
using WSS.Controller.Handlers;
using WSS.DAL;
using WSS.DAL.Exceptions;
using WSS.Service;
using WSS.View;

var appInfo = new AppInfo(
    Name: "LinenDish Warehouse Search System",
    Version: "1.0.0",
    CreatedOn: new DateOnly(2026, 8, 16),
    DeveloperName: "[Zabikhullohkhuja_Rastamkhujaev]",
    DeveloperEmail: "[Zabikhullohkhuja_Rastamkhujaev@student.itpu.uz]");

IView view = new ConsoleView();

var dataFilePath = args.Length > 0 ? args[0] : FindDataFile();

IProductRepository repository = new InventoryFileProductRepository(dataFilePath);
IProductService service = new ProductService(repository);

var handlers = new ICommandHandler[]
{
    new ListCommandHandler(service),
    new SearchCommandHandler(service),
    new ExitCommandHandler()
};
var controller = new CommandController(handlers);

IReadOnlyList<string> startupWarnings;
try
{
    startupWarnings = service.GetLoadWarnings();
}
catch (DataFileNotFoundException ex)
{
    view.ShowWelcome(appInfo);
    view.ShowError($"{ex.Message} Pass the file path as a command-line argument if it lives elsewhere.");
    return 1;
}

var runner = new AppRunner(view, controller, appInfo, startupWarnings);
runner.Run();
return 0;

static string FindDataFile()
{
    const string relativePath = "data/inventory.txt";

    var candidate = Path.Combine(Directory.GetCurrentDirectory(), relativePath);
    if (File.Exists(candidate))
        return candidate;

    // Fall back to walking up from the executable's directory (covers `dotnet run` from src/WSS.App).
    var dir = new DirectoryInfo(AppContext.BaseDirectory);
    while (dir is not null)
    {
        candidate = Path.Combine(dir.FullName, relativePath);
        if (File.Exists(candidate))
            return candidate;
        dir = dir.Parent;
    }

    // Nothing found — return the CWD-relative path so the "file not found" message is meaningful.
    return Path.Combine(Directory.GetCurrentDirectory(), relativePath);
}
