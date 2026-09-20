
namespace Core.Models;

public class CalcState
{
    public CalcState(decimal _currentValue, decimal _coollectedValue, Operation _currentOperation, bool _isDotInput, bool _isDotError, int _valuesAfterDot, bool _isEquallyInput, Operation _prevOperation, decimal _prevCollectedValue, decimal _prevFirstOperand)
    {
        CurrentValue = _currentValue;
        CollectedValue = _coollectedValue;
        CurrentOperation = _currentOperation;
        IsDotInput = _isDotInput;
        IsError = _isDotError;
        ValuesAfterDot = _valuesAfterDot;
        IsEquallyInput = _isEquallyInput;
        PrevOperation = _prevOperation;
        PrevCollectedValue = _prevCollectedValue;
        PrevFirstOperand = _prevFirstOperand;
    }
    public decimal CurrentValue;
    public decimal CollectedValue;
    public Operation CurrentOperation;
    public bool IsDotInput;
    public bool IsError;
    public int ValuesAfterDot;
    public bool IsEquallyInput;
    public decimal PrevCollectedValue;
    public Operation PrevOperation;
    public decimal PrevFirstOperand;
}
