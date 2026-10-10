using Core.ViewModels;
using Core.Models;
namespace UI
{
    public partial class CalculatorPage : ContentPage
    {
        private CalculatorViewModel _viewModel;

        public CalculatorPage(CalculatorViewModel vm)
        {
            InitializeComponent();
            BindingContext = vm;
            _viewModel = vm;
        }

        protected override void OnHandlerChanged()
        {
            base.OnHandlerChanged();
#if WINDOWS
            if (this.Handler?.PlatformView is Microsoft.Maui.Platform.ContentPanel nativeView)
            {
                nativeView.PreviewKeyUp += OnPlatformKeyUp;
            }
#endif
        }

        protected override void OnDisappearing()
        {
            base.OnDisappearing();
#if WINDOWS
            if (this.Handler?.PlatformView is Microsoft.Maui.Platform.ContentPanel nativeView)
            {
                nativeView.PreviewKeyUp -= OnPlatformKeyUp;
            }
#endif
        }

#if WINDOWS
        private void OnPlatformKeyUp(object sender, Microsoft.UI.Xaml.Input.KeyRoutedEventArgs input)
        {
            switch (input.Key)
            {
                case Windows.System.VirtualKey.Number0:
                    _viewModel.InputCommand.Execute(InputEnum.Zero);
                    input.Handled = true;
                    break;
                case Windows.System.VirtualKey.Number1:
                    _viewModel.InputCommand.Execute(InputEnum.One);
                    input.Handled = true;
                    break;
                case Windows.System.VirtualKey.Number2:
                    _viewModel.InputCommand.Execute(InputEnum.Two);
                    input.Handled = true;
                    break;
                case Windows.System.VirtualKey.Number3:
                    _viewModel.InputCommand.Execute(InputEnum.Three);
                    input.Handled = true;
                    break;
                case Windows.System.VirtualKey.Number4:
                    _viewModel.InputCommand.Execute(InputEnum.Four);
                    input.Handled = true;
                    break;
                case Windows.System.VirtualKey.Number5:
                    _viewModel.InputCommand.Execute(InputEnum.Five);
                    input.Handled = true;
                    break;
                case Windows.System.VirtualKey.Number6:
                    _viewModel.InputCommand.Execute(InputEnum.Six);
                    input.Handled = true;
                    break;
                case Windows.System.VirtualKey.Number7:
                    _viewModel.InputCommand.Execute(InputEnum.Seven);
                    input.Handled = true;
                    break;
                case Windows.System.VirtualKey.Number8:
                    _viewModel.InputCommand.Execute(InputEnum.Eight);
                    input.Handled = true;
                    break;
                case Windows.System.VirtualKey.Number9:
                    _viewModel.InputCommand.Execute(InputEnum.Nine);
                    input.Handled = true;
                    break;

                case Windows.System.VirtualKey.Add:
                    _viewModel.InputCommand.Execute(InputEnum.Plus);
                    input.Handled = true;
                    break;
                case Windows.System.VirtualKey.Subtract:
                    _viewModel.InputCommand.Execute(InputEnum.Minus);
                    input.Handled = true;
                    break;
                case Windows.System.VirtualKey.Multiply:
                    _viewModel.InputCommand.Execute(InputEnum.Multiply);
                    input.Handled = true;
                    break;
                case Windows.System.VirtualKey.Divide:
                    _viewModel.InputCommand.Execute(InputEnum.Divide);
                    input.Handled = true;
                    break;

                case Windows.System.VirtualKey.Decimal:
                    _viewModel.InputCommand.Execute(InputEnum.Decimal);
                    input.Handled = true;
                    break;
                case Windows.System.VirtualKey.Enter:
                    _viewModel.InputCommand.Execute(InputEnum.Equal);
                    input.Handled = true;
                    break;
                case Windows.System.VirtualKey.Back:
                    _viewModel.InputCommand.Execute(InputEnum.RemoveLast);
                    input.Handled = true;
                    break;
                case Windows.System.VirtualKey.Escape:
                    _viewModel.InputCommand.Execute(InputEnum.RemoveAll);
                    input.Handled = true;
                    break;

                default:
                    break;
            }
        }
#endif
    }
}