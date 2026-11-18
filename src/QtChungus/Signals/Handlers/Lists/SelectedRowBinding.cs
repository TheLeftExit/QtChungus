using System.Diagnostics.CodeAnalysis;
using System.Linq.Expressions;

namespace QtChungus.Internal
{
    public class SelectedRowBinding<TViewModel, TRow> : ISignalHandler<TViewModel>
        where TViewModel : class
        where TRow : class
    {
        private readonly QAbstractItemView _view;
        private readonly ViewModelPropertyInfo<TViewModel, TRow?> _viewModelPropertyInfo;

        public SelectedRowBinding(
            QAbstractItemView view,
            ViewModelPropertyInfo<TViewModel, TRow?> viewModelPropertyInfo
        )
        {
            _view = view;
            _viewModelPropertyInfo = viewModelPropertyInfo;
        }

        void ISignalHandler<TViewModel>.ProcessPropertyChanged(TViewModel viewModel, string? propertyName)
        {
            if (!_viewModelPropertyInfo.TestPropertyName(propertyName)) return;
            if (_view.ManagedModel is not QcListModel<TRow> listModel) return;
            if (!_viewModelPropertyInfo.CanRead) return;

            var row = _viewModelPropertyInfo.Read(viewModel);
            var index = row is null ? -1 : listModel.IndexOf(row);
            _view.CurrentIndex = index == -1 ? new() : new(listModel.UnmanagedModel, index, 0);
        }

        void ISignalHandler<TViewModel>.ProcessSignal(QObjectStar sender, ByteStar name, TViewModel viewModel)
        {
            if (name != "currentRowChanged"u8) return;
            if (sender != _view.SelectionModel.Handle) return;
            if (_view.ManagedModel is not QcListModel<TRow> listModel) return;
            if (!_viewModelPropertyInfo.CanWrite) return;

            var index = _view.CurrentIndex;
            var row = index.IsValid ? listModel[index.Row] : null;
            _viewModelPropertyInfo.Write(viewModel, row);
        }

        void IDisposable.Dispose() { }
    }
}