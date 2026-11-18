using System.ComponentModel;
using System.Reflection.Metadata;
using System.Runtime.InteropServices.Marshalling;

namespace QtChungus.Internal;

public readonly partial record struct QObjectStar(nint Handle)
{
    private const string libraryName = "libQtGlue";

    public QObjectStar() : this(0)
    {
        throw new InvalidOperationException("For safety elsewhere in the codebase, this is not allowed. Did you mean `@new`?");
    }
    public static readonly QObjectStar Null = default;
    public bool IsNull() => Handle is 0;

    [LibraryImport(libraryName)]
    private static partial void QcInvoke(int methodId, QObjectStar target, out CVariant returnValue, CVariant* parameters);
    internal unsafe void Invoke(int methodId, out CVariant returnValue, CVariant* parameters, [CallerMemberName] string memberName = null!)
    {
        if (IsNull() && memberName != "new")
        {
            throw new ArgumentNullException(nameof(QObject.Handle));
        }
        returnValue = default;
        QcInvoke(methodId, this, out returnValue, parameters);
    }

    [LibraryImport(libraryName)]
    private static partial void QcDelete(QObjectStar target);
    internal void Dispose()
    {
        if (IsNull()) throw new ArgumentNullException(nameof(QObject.Handle));
        QcDelete(this);
    }

    [LibraryImport(libraryName)]
    private static partial QObjectStar QcParent(QObjectStar target);
    internal QObjectStar Parent => IsNull() ? Null : QcParent(this);

    [LibraryImport(libraryName)]
    private static partial byte* QcClassName(QObjectStar target);
    internal unsafe string ClassName => Utf8StringMarshaller.ConvertToManaged(QcClassName(this))!;

    [LibraryImport(libraryName)]
    [return: MarshalAs(UnmanagedType.U1)]
    private static partial bool QcInherits(QObjectStar target, [MarshalAs(UnmanagedType.LPStr)] string className);
    internal bool IsAssignableTo<T>() where T : struct, IQObject
    {
        return IsNull() || QcInherits(this, T.ClassName);
    }
    internal bool Is<T>(out T result) where T : struct, IQObject
    {
        if (!IsNull() && QcInherits(this, T.ClassName))
        {
            result = default(T) with { Handle = this };
            return true;
        }
        result = default;
        return false;
    }
}
