using System.Collections.ObjectModel;
using System.ComponentModel;

namespace QtChungus.Internal;

public interface IQcList
{
    IDisposable Subscribe(IQcListSubscriber subscriber);
}

public interface IQcListSubscriber
{
    void PropertyChanged(int index, string? propertyName);
    void BeginInsertRows(int first, int last);
    void EndInsertRows();
    void BeginMoveRows(int sourceFirst, int sourceLast, int destination);
    void EndMoveRows();
    void BeginRemoveRows(int first, int last);
    void EndRemoveRows();
    void BeginResetModel();
    void EndResetModel();
}

public class QcList<T> : Collection<T>, IQcList
{
    private readonly List<IQcListSubscriber> _subscribers = new();
    public IDisposable Subscribe(IQcListSubscriber subscriber) => new Subscription(this, subscriber);
    private class Subscription : IDisposable
    {
        private readonly QcList<T> _list;
        private readonly IQcListSubscriber _subscriber;
        public Subscription(QcList<T> list, IQcListSubscriber listener)
        {
            _list = list;
            _subscriber = listener;
            _list._subscribers.Add(_subscriber);
        }
        public void Dispose()
        {
            _list._subscribers.Remove(_subscriber);
        }
    }

    private void HookPropertyChanged(T item)
    {
        if (item is INotifyPropertyChanged inpc) inpc.PropertyChanged += OnItemPropertyChanged;
    }
    private void UnhookPropertyChanged(T item)
    {
        if (item is INotifyPropertyChanged inpc) inpc.PropertyChanged -= OnItemPropertyChanged;
    }
    private void OnItemPropertyChanged(object? sender, PropertyChangedEventArgs e)
    {
        if (sender is not T item) return;
        var index = Items.IndexOf(item);
        _subscribers.ForEach(x => x.PropertyChanged(index, e.PropertyName));
    }

    protected override void InsertItem(int index, T item)
    {
        _subscribers.ForEach(x => x.BeginInsertRows(index, index));
        base.InsertItem(index, item);
        HookPropertyChanged(item);
        _subscribers.ForEach(x => x.EndInsertRows());
    }
    protected override void RemoveItem(int index)
    {
        _subscribers.ForEach(x => x.BeginRemoveRows(index, index));
        UnhookPropertyChanged(Items[index]);
        base.RemoveItem(index);
        _subscribers.ForEach(x => x.EndRemoveRows());
    }
    protected override void SetItem(int index, T item)
    {
        UnhookPropertyChanged(Items[index]);
        base.SetItem(index, item);
        HookPropertyChanged(item);
    }
    protected override void ClearItems()
    {
        _subscribers.ForEach(x => x.BeginResetModel());
        foreach (var item in Items) UnhookPropertyChanged(item);
        base.ClearItems();
        _subscribers.ForEach(x => x.EndResetModel());
    }
}
