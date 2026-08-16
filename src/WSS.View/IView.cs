using WSS.Domain;

namespace WSS.View;

/// <summary>
/// All user-facing I/O goes through this interface. The console implementation lives in
/// <see cref="ConsoleView"/>; swapping in a different implementation (tests, a GUI, ...) never
/// touches Controller or Service code.
/// </summary>
public interface IView
{
    void ShowWelcome(AppInfo appInfo);

    /// <summary>Reads the next command line, prefixing the prompt with the current role. Returns null on end-of-input (e.g. piped stdin closed).</summary>
    string? ReadCommand(string roleLabel);

    void ShowMessage(string message);

    void ShowError(string message);

    void ShowProducts(IReadOnlyList<Product> products);
}
