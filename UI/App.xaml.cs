using Microsoft.Extensions.DependencyInjection;

namespace UI
{
    public partial class App : Application
    {
        CalculatorPage page;

        public App(CalculatorPage _page)
        {
            InitializeComponent();
            page = _page;
        }

        protected override Window CreateWindow(IActivationState? activationState)
        {
            return new Window(page);
        }
    }
}