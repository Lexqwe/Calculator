namespace Core.Models;

internal class Calc
{
    internal decimal CurrentValue;
    internal decimal CollectedValue;
    internal decimal PrevCollectedValue;
    internal Operation CurrentOperation;
    internal Operation PrevOperation;
    internal bool IsStartInput;
    internal bool IsEquallyInput;
    internal bool IsError;
    internal bool IsDotInput;
    internal int ValuesAfterDot;
    internal decimal PrevFirstOperand;
}
