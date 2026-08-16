using WSS.Controller;
using WSS.Service;
using WSS.View;

namespace WSS.App;

/// <summary>
/// Drives the read-execute-print loop. Knows about View, Controller, and the session so that
/// none of those layers has to know about the others.
/// </summary>
public sealed class AppRunner
{
    private readonly IView _view;
    private readonly CommandController _controller;
    private readonly ISessionContext _sessionContext;
    private readonly AppInfo _appInfo;

    public AppRunner(IView view, CommandController controller, ISessionContext sessionContext, AppInfo appInfo)
    {
        _view = view ?? throw new ArgumentNullException(nameof(view));
        _controller = controller ?? throw new ArgumentNullException(nameof(controller));
        _sessionContext = sessionContext ?? throw new ArgumentNullException(nameof(sessionContext));
        _appInfo = appInfo ?? throw new ArgumentNullException(nameof(appInfo));
    }

    public async Task RunAsync()
    {
        _view.ShowWelcome(_appInfo);

        var help = await _controller.ExecuteAsync("HELP");
        if (help.Message is not null)
            _view.ShowMessage(help.Message);

        while (true)
        {
            var input = _view.ReadCommand(_sessionContext.Role.ToString());
            if (input is null)
            {
                _view.ShowMessage("Goodbye!");
                return;
            }

            var result = await _controller.ExecuteAsync(input);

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
