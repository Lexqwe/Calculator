

using Core.Models;
using Core.Services;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace Core.ViewModels;

public partial class CalculatorViewModel : ObservableObject
{
    private ICalc service;
    private CalcState state;
    [ObservableProperty] private string display;
    [ObservableProperty] private string expression;
    public CalculatorViewModel(ICalc _service)
    {
        service = _service;
        Refresh();
    }

    private void Refresh()
    {
        state = service.GetState();
        Display = state.Display;
        Expression = state.Expression;
    }

    
    [RelayCommand]
    private void Number(string input)
    {
        service.InputNumber(int.Parse(input));
        Refresh();
    }

    [RelayCommand]
    private void SelectOperation(Operation operation)
    {
        service.InputOperation(operation);
        Refresh();
    }

    [RelayCommand]
    private void Dot()
    {
        service.InputDot();
        Refresh();
    }

    [RelayCommand]
    private void Equall()
    {
        service.InputEquall();
        Refresh();
    }

    [RelayCommand]
    private void RemoveLast()
    {
        service.RemoveLast();
        Refresh();
    }

    [RelayCommand]
    private void RemoveAll()
    {
        service.RemoveAll();
        Refresh();
    }

    [RelayCommand]
    private void RemoveEntry()
    {
        service.RemoveEntry();
        Refresh();
    }

    [RelayCommand]
    private void ChangeSign()
    {
        service.ChangeSign();
        Refresh();
    }
}
