using System.Diagnostics.CodeAnalysis;
using System.Runtime.InteropServices;
using System.Runtime.InteropServices.Marshalling;
using System.Text;

namespace QtChungus.Internal;

public readonly ref struct ByteStar
{
    public ReadOnlySpan<byte> Value { get; }

    public ByteStar(ReadOnlySpan<byte> value) => Value = value;
    public ByteStar(byte* pointer) => Value = MemoryMarshal.CreateReadOnlySpanFromNullTerminated(pointer);

    public static bool operator ==(ByteStar left, ByteStar right) => left.Value.SequenceEqual(right.Value);
    public static bool operator !=(ByteStar left, ByteStar right) => !left.Value.SequenceEqual(right.Value);

    public static implicit operator ByteStar(ReadOnlySpan<byte> source) => new(source);

    // Implemented to satisfy compiler diagnostics, throws similarly to ReadOnlySpan's implementation of the same methods.
    public override bool Equals([NotNullWhen(true)] object? obj) => throw new NotSupportedException();
    public override int GetHashCode() => throw new NotSupportedException();
    public override string ToString()
    {
        fixed (byte* pointer = Value)
        {
            return Utf8StringMarshaller.ConvertToManaged(pointer)!;
        }
    }
}

public interface ISignalReceiver
{
    void ProcessSignal(QObjectStar sender, ByteStar signalName);
}

public class AdHocSignalReceiver(Action<QObjectStar, ByteStar> processSignal) : ISignalReceiver
{
    public void ProcessSignal(QObjectStar sender, ByteStar signalName) => processSignal(sender, signalName);
}

public unsafe static partial class QcSignalRouter
{
    private static Lazy<QcSignalRouter_Unmanaged> _router = new(() => new(&RouteSignalCore));
    public static void ConnectSignal(QObjectStar target, string signalSignature) => _router.Value.ConnectSignal(target, signalSignature);
    public static void ConnectEvents(QObjectStar target) => _router.Value.ConnectEvents(target);

    [UnmanagedCallersOnly]
    private static void RouteSignalCore(QObjectStar sender, byte* signalName)
    {
        var signalNameUtf8 = new ByteStar(signalName);
        var parentSignalReceiverFound = false;
        for (var nextSender = sender; nextSender.Handle != 0; nextSender = nextSender.Parent)
        {
            if (_subscribers.TryGetValue(nextSender, out var subscribers))
            {
                parentSignalReceiverFound = true;
                foreach (var subscriber in subscribers)
                {
                    subscriber.ProcessSignal(sender, signalNameUtf8);
                }
            }
        }
        if (!parentSignalReceiverFound)
        {
            throw new InvalidOperationException("We received a signal from a QObject without an ISignalReceiver parent!");
        }
    }

    private static Dictionary<QObjectStar, List<ISignalReceiver>> _subscribers = new();
    public static IDisposable Subscribe(QObjectStar target, ISignalReceiver signalReceiver)
    {
        if (!_subscribers.TryGetValue(target, out var subscribers))
        {
            subscribers = _subscribers[target] = new();
        }
        subscribers.Add(signalReceiver);
        return new Subscription(target, signalReceiver);
    }
    public static IDisposable Subscribe(QObjectStar target, Action<QObjectStar, ByteStar> signalReceiver)
    {
        return Subscribe(target, new AdHocSignalReceiver(signalReceiver));
    }

    private class Subscription : IDisposable
    {
        private QObjectStar _target;
        private ISignalReceiver _signalReceiver;
        public Subscription(QObjectStar target, ISignalReceiver signalReceiver)
        {
            _target = target;
            _signalReceiver = signalReceiver;
        }
        public void Dispose()
        {
            var list = _subscribers[_target];
            list.Remove(_signalReceiver);
            if (list.Count == 0)
            {
                _subscribers.Remove(_target);
            }
        }
    }
}
