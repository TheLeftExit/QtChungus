using System.IO.Pipelines;

namespace QtChungus;

public abstract class ViewBase<TWindow, TViewModel> : IView<TViewModel>, IDisposable
    where TWindow : struct, IQWindow
    where TViewModel : class
{
    private readonly SignalPipeline<TViewModel> _pipeline;
    private readonly TWindow _window;

    protected SignalPipeline<TViewModel> Pipeline => _pipeline;
    protected TWindow Window => _window;

    protected ViewBase(TWindow window)
    {
        _window = window;
        _pipeline = new SignalPipeline<TViewModel>();
    }

    public async Task ShowAsync(TViewModel viewModel)
    {
        using var signalManagerCore = new SignalReceiver<TViewModel>(Window.Handle, viewModel, Pipeline);
        Window.Show();
        await Window.WhenClosed();
    }

    public virtual void Dispose()
    {
        Window.Dispose();
    }
}

public sealed class AdHocView<TViewModel> : ViewBase<QWidget, TViewModel>, ISignalPipelineBuilder<TViewModel>
    where TViewModel : class
{
    public AdHocView(QWidget window) : base(window) { }

    public void AddSignalHandler(ISignalHandler<TViewModel> signalHandler)
    {
        Pipeline.AddSignalHandler(signalHandler);
    }
}

public abstract class View<TWindow, TViewModel> : ViewBase<TWindow, TViewModel>
    where TWindow : struct, IQWindow
    where TViewModel : class
{
    protected View() : base(new TWindow())
    {
        Configure(Window, Pipeline);
    }

    protected abstract void Configure(TWindow window, ISignalPipelineBuilder<TViewModel> builder);
}

public class MyView : View<QMainWindow, object>
{
    protected override void Configure(QMainWindow window, ISignalPipelineBuilder<object> builder)
    {
        throw new NotImplementedException();
    }
}