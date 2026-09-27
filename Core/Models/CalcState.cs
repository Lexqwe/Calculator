
namespace Core.Models;

public class CalcState
{
    public string Display;
    public string Expression;
    public CalcState(string _display, string _expression)
    {
        Display = _display;
        Expression = _expression;
    }
}
