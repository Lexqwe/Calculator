using CommunityToolkit.Mvvm.ComponentModel;
namespace Core.Models;

public partial class MemoryItem : ObservableObject
{
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(Display))]
    private double _value;
    public string Display => Value.ToString().Replace('.', ',');
    public MemoryItem(double value)
    {
        _value = value;
    }
}