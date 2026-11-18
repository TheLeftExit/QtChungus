using System.Linq.Expressions;
using System.Reflection;

namespace QtChungus.Internal
{
    public class CommandBinding<TViewModel, TWidget> : ISignalHandler<TViewModel>
        where TViewModel : class
        where TWidget : struct, IQObject
    {
        private readonly TWidget _widget;
        private readonly WidgetSignalInfo _signalInfo;
        private readonly ViewModelCommandInfo<TViewModel> _commandInfo;

        public CommandBinding(TWidget widget, WidgetSignalInfo signalInfo, ViewModelCommandInfo<TViewModel> commandInfo)
        {
            _widget = widget;
            _signalInfo = signalInfo;
            _commandInfo = commandInfo;

            signalInfo.Connect(widget);
        }

        void ISignalHandler<TViewModel>.ProcessSignal(QObjectStar sender, ByteStar name, TViewModel viewModel)
        {
            if (sender != _widget.Handle) return;
            if (!_signalInfo.TestSignalName(name)) return;

            _commandInfo.Invoke(viewModel);
        }

        void ISignalHandler<TViewModel>.ProcessPropertyChanged(TViewModel sender, string? propertyName) { }

        void IDisposable.Dispose() { }
    }
}


namespace QtChungus
{
    public static partial class ViewBuilderExtensions
    {
        public static void SetCommand<TViewModel, TWidget>(
            this ISignalPipelineBuilder<TViewModel> builder,
            TWidget widget,
            Expression<Func<TWidget, Action>> widgetCommandSelector,
            Expression<Func<TViewModel, Action>> viewModelCommandSelector
        )
            where TViewModel : class
            where TWidget : struct, IQObject
        {
            builder.AddSignalHandler(new CommandBinding<TViewModel, TWidget>(
                widget: widget,
                signalInfo: WidgetSignalInfo.FromMethod(widgetCommandSelector),
                commandInfo: ViewModelCommandInfo<TViewModel>.FromMethod(viewModelCommandSelector)
            ));
        }
    }
}
