using System.Diagnostics.CodeAnalysis;
using System.Linq.Expressions;
using System.Reflection;

namespace QtChungus.Internal;

[AttributeUsage(AttributeTargets.Method | AttributeTargets.Property)]
public sealed class QtSignalAttribute : Attribute
{
    public WidgetSignalInfo SignalInfo { get; }

    public QtSignalAttribute(string signalSignature)
    {
        SignalInfo = new(signalSignature);
    }
}

// Despite the name, these are used as generic "class getter/setter"/"struct getter/setter" delegates
public delegate T WidgetGetMethod<TOwner, T>(in TOwner owner) where TOwner : struct;
public delegate void WidgetSetMethod<TOwner, T>(in TOwner owner, T value) where TOwner : struct;

public delegate T ViewModelGetMethod<TOwner, T>(TOwner owner) where TOwner : class;
public delegate void ViewModelSetMethod<TOwner, T>(TOwner owner, T value) where TOwner : class;

public delegate void ViewModelCommand<TOwner>(TOwner owner) where TOwner : class;

public class WidgetSignalInfo
{
    private readonly byte[] _signalName;
    private readonly string _signalSignature;

    public WidgetSignalInfo(string signalSignature, string? signalName = null)
    {
        signalName ??= signalSignature.Substring(0, signalSignature.IndexOf('('));
        _signalName = Encoding.UTF8.GetBytes(signalName);
        _signalSignature = signalSignature;
    }
    public static WidgetSignalInfo? FromMember(MemberInfo member)
    {
        return member.GetCustomAttribute<QtSignalAttribute>()?.SignalInfo;
    }
    public static WidgetSignalInfo? FromProperty<TWidget, TValue>(Expression<Func<TWidget, TValue>> expression)
    {
        return FromMember(ExpressionHelper.ParseProperty(expression));
    }
    public static WidgetSignalInfo FromMethod<TWidget>(Expression<Func<TWidget, Action>> expression)
        where TWidget : struct, IQObject
    {
        return FromMember(ExpressionHelper.ParseMethod(expression)) ?? throw new NotSupportedException();
    }

    public void Connect<TWidget>(TWidget target) where TWidget : struct, IQObject
    {
        QcSignalRouter.ConnectSignal(target.Handle, _signalSignature);
    }
    public bool TestSignalName(ByteStar signalName) => signalName == _signalName;
}

public class WidgetPropertyInfo<TOwner, T> where TOwner : struct, IQObject
{
    private readonly WidgetGetMethod<TOwner, T> _getMethod;
    private readonly WidgetSetMethod<TOwner, T>? _setMethod;
    private readonly WidgetSignalInfo? _signalInfo;

    public WidgetPropertyInfo(
        WidgetGetMethod<TOwner, T> getMethod,
        WidgetSetMethod<TOwner, T>? setMethod,
        WidgetSignalInfo? signalInfo
    )
    {
        _getMethod = getMethod;
        _setMethod = setMethod;
        _signalInfo = signalInfo;
    }
    public static WidgetPropertyInfo<TOwner, T> FromProperty(PropertyInfo property)
    {
        ArgumentNullException.ThrowIfNull(property.GetMethod);
        return new(
            getMethod: property.GetMethod.CreateDelegate<WidgetGetMethod<TOwner, T>>(),
            setMethod: property.SetMethod?.CreateDelegate<WidgetSetMethod<TOwner, T>>(),
            signalInfo: WidgetSignalInfo.FromMember(property)
        );
    }
    public static WidgetPropertyInfo<TOwner, T> FromProperty(Expression<Func<TOwner, T>> expression)
    {
        return FromProperty(ExpressionHelper.ParseProperty(expression));
    }

    public T Read(TOwner owner) => _getMethod(owner);

    [MemberNotNullWhen(true, nameof(_setMethod))]
    public bool CanWrite => _setMethod is not null;
    public void Write(TOwner owner, T value)
    {
        if (!CanWrite) throw new InvalidOperationException();
        _setMethod(owner, value);
    }
    public void ConnectSignal(TOwner owner) => _signalInfo?.Connect(owner);
    public bool TestSignalName(ByteStar signalName) => _signalInfo?.TestSignalName(signalName) ?? false;
}

public class ViewModelPropertyInfo<TOwner, T> where TOwner : class
{
    private readonly ViewModelGetMethod<TOwner, T>? _getMethod;
    private readonly ViewModelSetMethod<TOwner, T>? _setMethod;
    private readonly string? _propertyName;

    public ViewModelPropertyInfo(
        ViewModelGetMethod<TOwner, T>? getMethod,
        ViewModelSetMethod<TOwner, T>? setMethod,
        string? propertyName
    )
    {
        _getMethod = getMethod;
        _setMethod = setMethod;
        _propertyName = propertyName;
    }

    public static ViewModelPropertyInfo<TOwner, T> FromProperty(PropertyInfo property)
    {
        return new(
            getMethod: property.GetMethod?.CreateDelegate<ViewModelGetMethod<TOwner, T>>(),
            setMethod: property.SetMethod?.CreateDelegate<ViewModelSetMethod<TOwner, T>>(),
            propertyName: property.Name
        );
    }
    public static ViewModelPropertyInfo<TOwner, T> FromProperty(Expression<Func<TOwner, T>> expression)
    {
        return FromProperty(ExpressionHelper.ParseProperty(expression));
    }

    [MemberNotNullWhen(true, nameof(_getMethod))]
    public bool CanRead => _getMethod is not null;
    public T Read(TOwner owner) => CanRead ? _getMethod(owner) : throw new InvalidOperationException();

    [MemberNotNullWhen(true, nameof(_setMethod))]
    public bool CanWrite => _setMethod is not null;
    public void Write(TOwner owner, T value)
    {
        if (!CanWrite) throw new InvalidOperationException();
        _setMethod(owner, value);
    }
    public bool TestPropertyName(string? propertyName) => propertyName is null || propertyName == _propertyName;
}

public class ViewModelCommandInfo<TOwner> where TOwner : class
{
    private readonly ViewModelCommand<TOwner> _command;

    public ViewModelCommandInfo(ViewModelCommand<TOwner> command)
    {
        _command = command;
    }
    public static ViewModelCommandInfo<TOwner> FromMethod(MethodInfo method)
    {
        return new(method.CreateDelegate<ViewModelCommand<TOwner>>());
    }
    public static ViewModelCommandInfo<TOwner> FromMethod(Expression<Func<TOwner, Action>> expression)
    {
        return FromMethod(ExpressionHelper.ParseMethod(expression));
    }

    public void Invoke(TOwner owner) => _command(owner);
}

public static class ExpressionHelper
{
    public static bool TryParseProperty<TOwner, TValue>(Expression<Func<TOwner, TValue>> expression, [NotNullWhen(true)] out PropertyInfo? result)
    {
        if (expression is { Body: MemberExpression { Member: PropertyInfo property } })
        {
            result = property;
            return true;
        }
        result = null;
        return false;
    }
    public static PropertyInfo ParseProperty<TOwner, TValue>(Expression<Func<TOwner, TValue>> expression)
    {
        if (TryParseProperty(expression, out var result)) return result;
        throw new NotSupportedException();
    }

    public static bool TryParseMethod<T>(Expression<Func<T, Action>> expression, [NotNullWhen(true)] out MethodInfo? result)
    {
        if (expression is { Body: UnaryExpression { Operand: MethodCallExpression { Object: ConstantExpression { Value: MethodInfo method } } } })
        {
            result = method;
            return true;
        }
        result = null;
        return false;
    }
    public static MethodInfo ParseMethod<T>(Expression<Func<T, Action>> expression)
    {
        if (TryParseMethod(expression, out var result)) return result;
        throw new NotSupportedException();
    }
}