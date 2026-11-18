using System.Collections.Specialized;
using System.ComponentModel;
using System.Linq.Expressions;

namespace QtChungus.Internal;

public class QcListModelColumn<TRow, TValue> : IQcModelColumn<TRow>
    where TRow : class
{
    private readonly string _name;
    private readonly string _caption;
    private readonly ViewModelGetMethod<TRow, TValue> _getMethod;
    private readonly ViewModelSetMethod<TRow, TValue>? _setMethod;
    private readonly CVariant.TypeCode _type;

    public QcListModelColumn(Expression<Func<TRow, TValue>> accessor, string? caption = null)
    {
        _type = CVariant.GetTypeCodeOrThrow<TValue>();
        if (!ExpressionHelper.TryParseProperty(accessor, out var propertyInfo))
        {
            throw new NotSupportedException();
        }
        _name = propertyInfo.Name;
        _caption = caption ?? _name;
        _getMethod = propertyInfo.GetMethod!.CreateDelegate<ViewModelGetMethod<TRow, TValue>>();
        _setMethod = propertyInfo.SetMethod?.CreateDelegate<ViewModelSetMethod<TRow, TValue>>();
    }

    string IQcModelColumn<TRow>.Name => _name;
    CVariant IQcModelColumn<TRow>.Caption => _caption;
    CVariant IQcModelColumn<TRow>.GetValue(TRow owner) => CVariant.Create(_getMethod(owner));
    bool IQcModelColumn<TRow>.Editable => _setMethod is not null;
    void IQcModelColumn<TRow>.SetValue(TRow owner, CVariant value) => _setMethod!(owner, value.Get<TValue>());
    CVariant.TypeCode IQcModelColumn<TRow>.Type => _type;
}

public interface IQcModelColumn<T> where T : class
{
    string Name { get; }
    CVariant Caption { get; }
    CVariant GetValue(T owner);
    bool Editable { get; }
    void SetValue(T owner, CVariant value);
    CVariant.TypeCode Type { get; }
}

public partial class QcListModel<T> : QcAbstractItemModel, IQcListSubscriber where T : class
{
    private readonly QcList<T> _list;
    private readonly IQcModelColumn<T>[] _columns;
    private readonly IDisposable _subscription;

    internal T this[int index] => _list[index];
    internal int IndexOf(T row) => _list.IndexOf(row);

    public QcListModel(QcList<T> list, IQcModelColumn<T>[] columns)
    {
        _list = list;
        _columns = columns;
        _subscription = _list.Subscribe(this);
    }

    public override void Dispose()
    {
        _subscription.Dispose();
        base.Dispose();
    }

    protected override CModelIndex CreateIndex(int row, int column, CModelIndex parent)
    {
        return new(UnmanagedModel, row, column);
    }

    protected override int GetColumnCount(CModelIndex parent)
    {
        if (parent.IsValid) return 0;
        return _columns.Length;
    }

    protected override CVariant GetData(CModelIndex index, QtItemDataRole role)
    {
        if (role is not QtItemDataRole.DisplayRole and not QtItemDataRole.EditRole) return new();
        return _columns[index.Column].GetValue(_list[index.Row]);
    }

    protected override QtItemFlag GetFlags(CModelIndex index)
    {
        var result = QtItemFlag.Default;
        if (_columns[index.Column].Editable)
        {
            result |= QtItemFlag.ItemIsEditable;
        }
        return result;
    }

    protected override CVariant GetHeaderData(int section, QtOrientation orientation, QtItemDataRole role)
    {
        if (role is not QtItemDataRole.DisplayRole) return new();
        return _columns[section].Caption;
    }

    protected override CModelIndex GetParent(CModelIndex index)
    {
        return new();
    }

    protected override int GetRowCount(CModelIndex parent)
    {
        if (parent.IsValid)
        {
            return 0;
        }
        return _list.Count;
    }

    protected override bool TrySetData(CModelIndex index, CVariant value, QtItemDataRole role)
    {
        var column = _columns[index.Column];
        if (!column.Editable)
        {
            return false;
        }
        column.SetValue(_list[index.Row], value);
        return true;
    }

    void IQcListSubscriber.BeginInsertRows(int first, int last) => UnmanagedModel.BeginInsertRows(new(), first, last);
    void IQcListSubscriber.BeginMoveRows(int sourceFirst, int sourceLast, int destination) => UnmanagedModel.BeginMoveRows(new(), sourceFirst, sourceLast, new(), destination);
    void IQcListSubscriber.BeginRemoveRows(int first, int last) => UnmanagedModel.BeginRemoveRows(new(), first, last);
    void IQcListSubscriber.BeginResetModel() => UnmanagedModel.BeginResetModel();
    void IQcListSubscriber.EndInsertRows() => UnmanagedModel.EndInsertRows();
    void IQcListSubscriber.EndMoveRows() => UnmanagedModel.EndMoveRows();
    void IQcListSubscriber.EndRemoveRows() => UnmanagedModel.EndRemoveRows();
    void IQcListSubscriber.EndResetModel() => UnmanagedModel.EndResetModel();
    void IQcListSubscriber.PropertyChanged(int index, string? propertyName)
    {
        if (propertyName is null)
        {
            UnmanagedModel.DataChanged(new(UnmanagedModel, index, 0), new(UnmanagedModel, index, _columns.Length - 1));
            return;
        }
        for (int i = 0; i < _columns.Length; i++)
        {
            if (_columns[i].Name == propertyName)
            {
                UnmanagedModel.DataChanged(new(UnmanagedModel, index, i), new(UnmanagedModel, index, i));
                return;
            }
        }
    }
}