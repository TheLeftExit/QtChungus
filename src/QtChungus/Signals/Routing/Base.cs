namespace QtChungus.Internal;

public interface ISignalPipelineBuilder<TViewModel>
    where TViewModel : class
{
    void AddSignalHandler(ISignalHandler<TViewModel> signalHandler);
}

public interface ISignalHandler<TViewModel> : IDisposable
    where TViewModel : class
{
    void ProcessSignal(QObjectStar sender, ByteStar name, TViewModel viewModel);
    void ProcessPropertyChanged(TViewModel viewModel, string? propertyName);
}

public interface ISignalPipeline<TViewModel> : ISignalPipelineBuilder<TViewModel>, ISignalHandler<TViewModel>
    where TViewModel : class;

public interface IView<TViewModel>
    where TViewModel : class
{
    Task ShowAsync(TViewModel viewModel);
}
