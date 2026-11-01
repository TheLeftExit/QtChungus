namespace QtChungus;

// still yet to decide how to name this class or where to move this method
public static class ViewHelpers
{
    public static async Task WhenClosed<T>(this T window) where T : struct, IQWindow
    {
        var handle = window.Handle;
        QcSignalRouter.ConnectEvents(handle);
        using var closeSignal = new SemaphoreSlim(0);
        using var subscription = QcSignalRouter.Subscribe(handle, (sender, signalName) =>
        {
            if (sender == handle && signalName == "QEvent::Close"u8) closeSignal.Release();
        });
        while (QWidget.FromHandle(handle).Visible)
        {
            await closeSignal.WaitAsync();
        }
    }
}