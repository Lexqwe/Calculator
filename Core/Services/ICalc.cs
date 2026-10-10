using Core.Models;

namespace Core.Services;

public interface ICalc
{
    string Display { get; }
    string Expression { get; }
    void Input(InputEnum inputEnum);
}
