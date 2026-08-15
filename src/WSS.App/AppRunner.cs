using WSS.Controller;
using WSS.View;

namespace WSS.App;

/// <summary>
/// Drives the read-execute-print loop. Knows about both View and Controller so that
/// neither of those layers has to know about the other.
/// </summary>
public sealed class AppRunner
{
    private readonly IView _view;
    private readonly CommandController _controller;
    private readonly AppInfo _appInfo;
    private readonly IReadOnlyList<string> _startupWarnings;

    public AppRunner(IView view, CommandController controller, AppInfo appInfo, IReadOnlyList<string> startupWarnings)
    {
        _view = view ?? throw new ArgumentNullException(nameof(view));
        _controller = controller ?? throw new ArgumentNullException(nameof(controller));
        _appInfo = appInfo ?? throw new ArgumentNullException(nameof(appInfo));
        _startupWarnings = startupWarnings ?? throw new ArgumentNullException(nameof(startupWarnings));
    }

    public void Run()
    {
        _view.ShowWelcome(_appInfo);

        foreach (var warning in _startupWarnings)
            _view.ShowError($"[inventory file] {warning}");

        var help = _controller.Execute("HELP");
        if (help.Message is not null)
            _view.ShowMessage(help.Message);

        while (true)
        {
            var input = _view.ReadCommand();
            if (input is null)
            {
                _view.ShowMessage("Goodbye!");
                return;
            }

            var result = _controller.Execute(input);

            if (result.Products is not null)
                _view.ShowProducts(result.Products);

            if (result.Message is not null)
            {
                if (result.IsSuccess)
                    _view.ShowMessage(result.Message);
                else
                    _view.ShowError(result.Message);
            }

            if (result.ShouldExit)
                return;
        }
    }
}
