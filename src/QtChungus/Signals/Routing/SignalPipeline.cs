namespace QtChungus.Internal;

public sealed class SignalPipeline<TViewModel> : ISignalPipeline<TViewModel>
    where TViewModel : class
{
    private readonly List<ISignalHandler<TViewModel>> _signalHandlers;

    public SignalPipeline()
    {
        _signalHandlers = new();
    }

    public void AddSignalHandler(ISignalHandler<TViewModel> signalHandler)
    {
        _signalHandlers.Add(signalHandler);
    }

    public void Dispose()
    {
        foreach (var handler in _signalHandlers)
        {
            handler.Dispose();
        }
    }

    public void ProcessPropertyChanged(TViewModel viewModel, string? propertyName)
    {
        foreach (var handler in _signalHandlers)
        {
            handler.ProcessPropertyChanged(viewModel, propertyName);
        }
    }

    public void ProcessSignal(QObjectStar sender, ByteStar name, TViewModel viewModel)
    {
        foreach (var handler in _signalHandlers)
        {
            handler.ProcessSignal(sender, name, viewModel);
        }
    }
}
