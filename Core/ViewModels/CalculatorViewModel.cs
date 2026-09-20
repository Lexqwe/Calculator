

using Core.Models;
using Core.Services;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace Core.ViewModels;

public partial class CalculatorViewModel : ObservableObject
{
    private ICalc service;
    private CalcState state;
    [ObservableProperty] private string? display;
    [ObservableProperty] private string? expression;
    [ObservableProperty] private bool hasError;
    public CalculatorViewModel(ICalc _service)
    {
        service = _service;
        state = service.GetState();
        Refresh();
    }

    private void Refresh()
    {
        Display = BuildDisplay(state);
        Expression = BuildExxpression(state);
        HasError = state.IsError;
    }

    private string BuildDisplay(CalcState state)
    {
        if (state.IsError)
        {
            return "Ошибка";
        }
        else if(state.IsDotInput == true && state.ValuesAfterDot == 0)
        {
            return state.CurrentValue.ToString() + ",";
        }
        else if (state.ValuesAfterDot > 0)
        {
            return state.CurrentValue.ToString($"F{state.ValuesAfterDot}");
        }
        else
        {
            return state.CurrentValue.ToString();
        }

    }

    private string BuildExxpression(CalcState state)
    {
        string prevop = OperationToSymbol(state.PrevOperation);
        string op = OperationToSymbol(state.CurrentOperation);
        if (state.IsEquallyInput)
        {
            return state.PrevFirstOperand.ToString() +
            prevop +
            state.PrevCollectedValue.ToString() +
            "=";
        }
        else
        {
            if(state.CurrentOperation == Operation.None)
            {
                return "";
            }
            return state.CollectedValue.ToString() + op;
        }
    }

    private string OperationToSymbol(Operation op)
    {
        switch (op)
        {
            case Operation.Addition:
                return "+";
            case Operation.Subtraction:
                return "-";
            case Operation.Multiplication:
                return "*";
            case Operation.Division:
                return "/";
            default:
                return "";
        }
    }

    [RelayCommand]
    private void Number(string input)
    {
        service.InputNumber(int.Parse(input));
        state = service.GetState();
        Refresh();
    }

    [RelayCommand]
    private void SelectOperation(Operation operation)
    {
        service.InputOperation(operation);
        state = service.GetState();
        Refresh();
    }

    [RelayCommand]
    private void Dot()
    {
        service.InputDot();
        state = service.GetState();
        Refresh();
    }

    [RelayCommand]
    private void Equall()
    {
        service.InputEquall();
        state = service.GetState();
        Refresh();
    }

    [RelayCommand]
    private void RemoveLast()
    {
        service.RemoveLast();
        state = service.GetState();
        Refresh();
    }

    [RelayCommand]
    private void RemoveAll()
    {
        service.RemoveAll();
        state = service.GetState();
        Refresh();
    }

    [RelayCommand]
    private void RemoveEntry()
    {
        service.RemoveEntry();
        state = service.GetState();
        Refresh();
    }

    [RelayCommand]
    private void ChangeSign()
    {
        service.ChangeSign();
        state = service.GetState();
        Refresh();
    }
}
