using Core.Models;
using Core.Services;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace Core.ViewModels;

public partial class CalculatorViewModel : ObservableObject
{
    private ICalc _service;
    [ObservableProperty] 
    private string _display;
    [ObservableProperty] 
    private string _expression;
    [ObservableProperty]
    private bool _isMemoryPanelVisible = false;
    [ObservableProperty]
    private bool _isHistoryPanelVisible = false;
    public bool HasMemory => _service.HasMemory;
    public IEnumerable<Note> History => _service.History;
    public IEnumerable<MemoryItem> Memory => _service.Memory;
    public CalculatorViewModel(ICalc service)
    {
        _service = service;
        Refresh();
    }

    [RelayCommand]
    private void ToggleHistoryPanel()
    {
        IsHistoryPanelVisible = !IsHistoryPanelVisible;
    }

    [RelayCommand]
    private void ToggleMemoryPanel()
    {
        IsMemoryPanelVisible = !IsMemoryPanelVisible;
    }

    private void Refresh()
    {
        Display = _service.Display;
        Expression = _service.Expression;
        OnPropertyChanged(nameof(HasMemory));
    }

    [RelayCommand]
    private void Input(InputEnum input)
    {
        _service.ServiceInput(input);
        Refresh();
    }

    [RelayCommand]
    private void HistoryInput(Note note)
    {
        _service.ServiceHistoryInput(note);
        Refresh();
    }

    [RelayCommand]
    private void MemoryUse(MemoryItem item)
    {
        _service.ServiceMemoryUse(item);
        Refresh();
    }
    [RelayCommand]
    private void MemoryDeleteItem(MemoryItem item) => _service.ServiceMemoryDeleteItem(item);

    [RelayCommand]
    private void MemoryAddItem(MemoryItem item) => _service.ServiceMemoryAddItem(item);

    [RelayCommand]
    private void MemorySubtractItem(MemoryItem item) => _service.ServiceMemorySubtractItem(item);
}
