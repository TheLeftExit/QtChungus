namespace QtChungus.Internal;

internal static class QObjectHelpers
{
    public static void ThrowAbstract()
    {
        throw new NotSupportedException($"Attempted to create an instance of an abstract class.");
    }

    public static void ThrowParametersRequired()
    {
        throw new NotSupportedException($"Attempted to call a parameterless constructor on a type that doesn't have it.");
    }

    public static void ThrowSignal()
    {
        throw new NotSupportedException($"Attempted to invoke a signal marker method.");
    }

    public static QObjectStar GetHandleOrThrow(QObjectStar handle)
    {
        return handle.IsNull() ? throw new ArgumentNullException(nameof(IQObject.Handle)) : handle;
    }

    public static QObjectStar SetHandle<T>(QObjectStar oldHandle, QObjectStar newHandle) where T : struct, IQObject
    {
        if (!oldHandle.IsNull())
        {
            throw new InvalidOperationException("Attempted to overwrite a managed QObject's handle.");
        }
        if (!newHandle.IsAssignableTo<T>())
        {
            throw new InvalidOperationException($"Attempted to assign an unmanaged {newHandle.ClassName} to a managed {T.ClassName}.");
        }
        return newHandle;
    }
}