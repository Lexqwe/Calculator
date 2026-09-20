using Core.ViewModels;
using Core.Models;
namespace UI
{
    public partial class CalculatorPage : ContentPage
    {
        private CalculatorViewModel viewModel;

        public CalculatorPage(CalculatorViewModel vm)
        {
            InitializeComponent();
            BindingContext = vm;
            viewModel = vm;
        }

        protected override void OnHandlerChanged()
        {
            base.OnHandlerChanged();
#if WINDOWS
            if(this.Handler?.PlatformView is Microsoft.Maui.Platform.ContentPanel nativeView)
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
                    viewModel.NumberCommand.Execute("0");
                    input.Handled = true;
                    break;
                case Windows.System.VirtualKey.Number1:
                    viewModel.NumberCommand.Execute("1");
                    input.Handled = true;
                    break;
                case Windows.System.VirtualKey.Number2:
                    viewModel.NumberCommand.Execute("2");
                    input.Handled = true;
                    break;
                case Windows.System.VirtualKey.Number3:
                    viewModel.NumberCommand.Execute("3");
                    input.Handled = true;
                    break;
                case Windows.System.VirtualKey.Number4:
                    viewModel.NumberCommand.Execute("4");
                    input.Handled = true;
                    break;
                case Windows.System.VirtualKey.Number5:
                    viewModel.NumberCommand.Execute("5");
                    input.Handled = true;
                    break;
                case Windows.System.VirtualKey.Number6:
                    viewModel.NumberCommand.Execute("6");
                    input.Handled = true;
                    break;
                case Windows.System.VirtualKey.Number7:
                    viewModel.NumberCommand.Execute("7");
                    input.Handled = true;
                    break;
                case Windows.System.VirtualKey.Number8:
                    viewModel.NumberCommand.Execute("8");
                    input.Handled = true;
                    break;
                case Windows.System.VirtualKey.Number9:
                    viewModel.NumberCommand.Execute("9");
                    input.Handled = true;
                    break;

                case Windows.System.VirtualKey.Add:
                    viewModel.SelectOperationCommand.Execute(Operation.Addition);
                    input.Handled = true;
                    break;
                case Windows.System.VirtualKey.Subtract:
                    viewModel.SelectOperationCommand.Execute(Operation.Subtraction);
                    input.Handled = true;
                    break;
                case Windows.System.VirtualKey.Multiply:
                    viewModel.SelectOperationCommand.Execute(Operation.Multiplication);
                    input.Handled = true;
                    break;
                case Windows.System.VirtualKey.Divide:
                    viewModel.SelectOperationCommand.Execute(Operation.Division);
                    input.Handled = true;
                    break;

                case Windows.System.VirtualKey.Decimal:
                    viewModel.DotCommand.Execute(null);
                    input.Handled = true;
                    break;
                case Windows.System.VirtualKey.Enter:
                    viewModel.EquallCommand.Execute(null);
                    input.Handled = true;
                    break;
                case Windows.System.VirtualKey.Back: 
                    viewModel.RemoveLastCommand.Execute(null);
                    input.Handled = true;
                    break;
                case Windows.System.VirtualKey.Escape:
                    viewModel.RemoveAllCommand.Execute(null);
                    input.Handled = true;
                    break;

                default:
                    break;
            }
        }
#endif
    }
}
