using System.Threading.Tasks.Sources;

namespace QtChungus.TopLevelAwaitTest;

public static class Application
{
    private static IValueTaskSource _source = new ValueTaskSource();
    private static QApplication _qApp;
    private static (Action<object?> Callback, object? State) _continuation;

    public static StartAwaitable RunAsync(string[]? args = null)
    {
        return new StartAwaitable(args);
    }

    public readonly struct StartAwaitable(string[]? args) : INotifyCompletion
    {
        public StartAwaitable GetAwaiter() => this;
        public bool IsCompleted => false;
        public void OnCompleted(Action continuation)
        {
            _qApp = new QApplication(args);
            var oldSynchronizationContext = SynchronizationContext.Current;
            var synchronizationContext = new QcSynchronizationContext();
            SynchronizationContext.SetSynchronizationContext(synchronizationContext);

            synchronizationContext.Post(static s => ((Action)s!)(), continuation);
            _qApp.Exec();

            SynchronizationContext.SetSynchronizationContext(oldSynchronizationContext);
            _qApp.SendPostedEvents();
            synchronizationContext.Dispose();
            _qApp.Dispose();
            _continuation.Callback(_continuation.State);
        }
        public AsyncDisposable GetResult() => new();
    }

    public readonly struct AsyncDisposable : IAsyncDisposable
    {
        public ValueTask DisposeAsync()
        {
            _qApp.Exit(0);
            return new(_source, 0);
        }
    }

    private class ValueTaskSource : IValueTaskSource
    {
        public void GetResult(short token) { }

        public ValueTaskSourceStatus GetStatus(short token) => ValueTaskSourceStatus.Pending;

        public void OnCompleted(Action<object?> continuation, object? state, short token, ValueTaskSourceOnCompletedFlags flags)
        {
            _continuation = (continuation, state);
            _qApp.Exit(0);
        }
    }
}