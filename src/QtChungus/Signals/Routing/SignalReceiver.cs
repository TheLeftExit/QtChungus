using System.ComponentModel;

namespace QtChungus.Internal;

public sealed class SignalReceiver<TViewModel> : ISignalReceiver, IDisposable
    where TViewModel : class
{
    private readonly TViewModel _viewModel;
    private readonly ISignalHandler<TViewModel> _signalHandler;
    private readonly IDisposable _signalSubscription;

    public SignalReceiver(QObjectStar handle, TViewModel viewModel, ISignalHandler<TViewModel> signalHandler)
    {
        _viewModel = viewModel;
        _signalHandler = signalHandler;
        _signalSubscription = QcSignalRouter.Subscribe(handle, this);

        if (_viewModel is INotifyPropertyChanged bindableViewModel)
        {
            bindableViewModel.PropertyChanged += OnPropertyChanged;
        }

        OnPropertyChanged(viewModel, new PropertyChangedEventArgs(null));
    }

    public void Dispose()
    {
        _signalSubscription.Dispose();
        if (_viewModel is INotifyPropertyChanged bindableViewModel)
        {
            bindableViewModel.PropertyChanged -= OnPropertyChanged;
        }
    }

    void ISignalReceiver.ProcessSignal(QObjectStar sender, ByteStar signalName)
    {
        _signalHandler.ProcessSignal(sender, signalName, _viewModel);
    }

    private void OnPropertyChanged(object? sender, PropertyChangedEventArgs e)
    {
        _signalHandler.ProcessPropertyChanged((TViewModel)sender!, e.PropertyName);
    }
}
