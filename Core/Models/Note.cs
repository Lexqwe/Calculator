namespace Core.Models;

public class Note
{
    public string Expression { get; } = string.Empty;
    public string Display { get; } = string.Empty;

    internal Calc State { get; }
    internal Note(string expression, string display, Calc state)
    {
        Expression = expression;
        Display = display;

        State = new Calc
        {
            Display = state.Display,
            FirstOperand = state.FirstOperand,
            PrevOperand = state.PrevOperand,
            PrevFirstOperand = state.PrevFirstOperand,
            Operation = state.Operation,
            PrevOperation = state.PrevOperation,
            IsStartInput = state.IsStartInput,
            IsEquallyInput = state.IsEquallyInput,
            IsError = state.IsError,
            IsSquareRootInput = state.IsSquareRootInput
        };
    }
}


