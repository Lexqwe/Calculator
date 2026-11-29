using Core.Models;

namespace Core.Services;

public interface ICalc
{
    string Display { get; }
    string Expression { get; }
    IEnumerable<Note> History { get; }
    IEnumerable<MemoryItem> Memory { get; }
    bool HasMemory { get; }
    void ServiceInput(InputEnum inputEnum);
    void ServiceHistoryInput(Note note);
    void ServiceMemoryUse(MemoryItem item);
    void ServiceMemoryAddItem(MemoryItem item);
    void ServiceMemorySubtractItem(MemoryItem item);
    void ServiceMemoryDeleteItem(MemoryItem item);
}
