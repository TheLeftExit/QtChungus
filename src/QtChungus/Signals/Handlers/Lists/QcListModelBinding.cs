using System.Linq.Expressions;
using System.Runtime.InteropServices;

namespace QtChungus.Internal
{
    public class QcListModelBinding<TViewModel, TRow> : ISignalHandler<TViewModel>
        where TViewModel : class
        where TRow : class
    {
        private readonly QAbstractItemView _view;
        private readonly ViewModelPropertyInfo<TViewModel, QcList<TRow>> _viewModelPropertyInfo;
        private readonly IQcModelColumn<TRow>[] _columns;

        public QcListModelBinding(
            QAbstractItemView view,
            ViewModelPropertyInfo<TViewModel, QcList<TRow>> viewModelPropertyInfo,
            IQcModelColumn<TRow>[] columns
        )
        {
            if (!viewModelPropertyInfo.CanRead) throw new ArgumentException();
            _view = view;
            _viewModelPropertyInfo = viewModelPropertyInfo;
            _columns = columns;
        }

        private void DestroyModel() => _view.ManagedModel?.Dispose();
        private void CreateModel(TViewModel viewModel)
        {
            var list = _viewModelPropertyInfo.Read(viewModel);
            _view.ManagedModel = new QcListModel<TRow>(list, _columns);
            _view.SelectionModel.ConnectCurrentRowChanged();
        }

        void ISignalHandler<TViewModel>.ProcessSignal(QObjectStar sender, ByteStar name, TViewModel viewModel) { }

        void ISignalHandler<TViewModel>.ProcessPropertyChanged(TViewModel sender, string? propertyName)
        {
            if (!_viewModelPropertyInfo.TestPropertyName(propertyName)) return;
            DestroyModel();
            CreateModel(sender);
        }

        void IDisposable.Dispose()
        {
            DestroyModel();
        }
    }

    public class ListModelBindingBuilder<TViewModel, TRow>
        where TViewModel : class
        where TRow : class
    {
        private readonly QAbstractItemView _view;
        private readonly ViewModelPropertyInfo<TViewModel, QcList<TRow>> _viewModelPropertyInfo;
        private readonly List<IQcModelColumn<TRow>> _columns;
        private readonly List<ISignalHandler<TViewModel>> _handlers;

        public ListModelBindingBuilder(
            QAbstractItemView view,
            ViewModelPropertyInfo<TViewModel, QcList<TRow>> viewModelPropertyInfo
        )
        {
            _view = view;
            _viewModelPropertyInfo = viewModelPropertyInfo;
            _columns = new();
            _handlers = new();
        }

        public void AddColumn<TValue>(Expression<Func<TRow, TValue>> accessor, string? caption = null)
        {
            _columns.Add(new QcListModelColumn<TRow, TValue>(accessor, caption));
        }

        public void BindSelectedRow(Expression<Func<TViewModel, TRow?>> viewModelPropertySelector)
        {
            _handlers.Add(new SelectedRowBinding<TViewModel, TRow>(
                _view,
                ViewModelPropertyInfo<TViewModel, TRow?>.FromProperty(viewModelPropertySelector)
            ));
        }
        
        /*
        public void BindSelectedIndex(Expression<Func<TViewModel, int>> viewModelPropertySelector)
        {
            throw new NotImplementedException();
        }
        */

        internal void Apply(ISignalPipelineBuilder<TViewModel> builder)
        {
            builder.AddSignalHandler(new QcListModelBinding<TViewModel, TRow>(
                view: _view,
                viewModelPropertyInfo: _viewModelPropertyInfo,
                columns: _columns.ToArray()
            ));
            foreach(var handler in _handlers)
            {
                builder.AddSignalHandler(handler);
            }
        }
    }
}

namespace QtChungus
{
    public static partial class ViewBuilderExtensions
    {
        public static void SetModel<TViewModel, TRow>(
            this ISignalPipelineBuilder<TViewModel> builder,
            QAbstractItemView widget,
            Expression<Func<TViewModel, QcList<TRow>>> viewModelPropertySelector,
            Action<ListModelBindingBuilder<TViewModel, TRow>> configure
        )
            where TViewModel : class
            where TRow : class
        {
            var bindingBuilder = new ListModelBindingBuilder<TViewModel, TRow>(
                widget,
                ViewModelPropertyInfo<TViewModel, QcList<TRow>>.FromProperty(viewModelPropertySelector)
            );
            configure(bindingBuilder);
            bindingBuilder.Apply(builder);
        }
    }
}


