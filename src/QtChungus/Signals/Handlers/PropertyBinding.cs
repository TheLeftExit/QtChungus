using System.Linq.Expressions;
using System.Reflection;

namespace QtChungus.Internal
{
    public class PropertyBinding<TViewModel, TWidget, TValue> : ISignalHandler<TViewModel>
        where TViewModel : class
        where TWidget : struct, IQObject
    {
        private readonly TWidget _widget;
        private readonly WidgetPropertyInfo<TWidget, TValue> _widgetPropertyInfo;
        private readonly ViewModelPropertyInfo<TViewModel, TValue> _viewModelPropertyInfo;

        public PropertyBinding(
            TWidget widget,
            WidgetPropertyInfo<TWidget, TValue> widgetPropertyInfo,
            ViewModelPropertyInfo<TViewModel, TValue> viewModelPropertyInfo
        )
        {
            CVariant.GetTypeCodeOrThrow<TValue>();
            _widget = widget;
            _widgetPropertyInfo = widgetPropertyInfo;
            _viewModelPropertyInfo = viewModelPropertyInfo;
            widgetPropertyInfo.ConnectSignal(widget);
        }

        void ISignalHandler<TViewModel>.ProcessSignal(QObjectStar sender, ByteStar name, TViewModel viewModel)
        {
            if (sender != _widget.Handle) return;
            if (!_widgetPropertyInfo.TestSignalName(name)) return;

            if (!_viewModelPropertyInfo.CanWrite) return;

            var newValue = _widgetPropertyInfo.Read(_widget);
            if (!_viewModelPropertyInfo.CanRead)
            {
                var currentValue = _viewModelPropertyInfo.Read(viewModel);
                if (EqualityComparer<TValue>.Default.Equals(newValue, currentValue)) return;
            }
            _viewModelPropertyInfo.Write(viewModel, newValue);
        }

        void ISignalHandler<TViewModel>.ProcessPropertyChanged(TViewModel sender, string? propertyName)
        {
            if (!_viewModelPropertyInfo.TestPropertyName(propertyName)) return;

            if (!_viewModelPropertyInfo.CanRead || !_widgetPropertyInfo.CanWrite) return;

            var newValue = _viewModelPropertyInfo.Read(sender);
            var currentValue = _widgetPropertyInfo.Read(_widget);
            if (EqualityComparer<TValue>.Default.Equals(newValue, currentValue)) return;
            _widgetPropertyInfo.Write(_widget, newValue);
        }

        void IDisposable.Dispose() { }
    }
}

namespace QtChungus
{
    public static partial class ViewBuilderExtensions
    {
        public static void SetBinding<TViewModel, TWidget, TValue>(
            this ISignalPipelineBuilder<TViewModel> builder,
            TWidget widget,
            Expression<Func<TWidget, TValue>> widgetPropertySelector,
            Expression<Func<TViewModel, TValue>> viewModelPropertySelector
        )
            where TViewModel : class
            where TWidget : struct, IQObject
        {
            builder.AddSignalHandler(new PropertyBinding<TViewModel, TWidget, TValue>(
                widget: widget,
                widgetPropertyInfo: WidgetPropertyInfo<TWidget, TValue>.FromProperty(widgetPropertySelector),
                viewModelPropertyInfo: ViewModelPropertyInfo<TViewModel, TValue>.FromProperty(viewModelPropertySelector)
            ));
        }
    }
}