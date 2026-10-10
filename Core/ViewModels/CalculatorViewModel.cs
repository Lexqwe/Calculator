

using Core.Models;
using Core.Services;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace Core.ViewModels;

public partial class CalculatorViewModel : ObservableObject
{
    private ICalc service;
    [ObservableProperty] private string display;
    [ObservableProperty] private string expression;
    public CalculatorViewModel(ICalc _service)
    {
        service = _service;
        Refresh();
    }

    private void Refresh()
    {
        Display = service.Display;
        Expression = service.Expression;
    }
    
    [RelayCommand]
    private void Input(InputEnum input)
    {
        service.Input(input);
        Refresh();
    }
}
