namespace Core.Models;

internal class Calc
{
    internal string Display = "0";
    internal double? FirstOperand;
    internal double? PrevOperand;
    internal double? PrevFirstOperand;
    internal InputEnum? Operation;
    internal InputEnum? PrevOperation;
    internal bool IsStartInput;
    internal bool IsEquallyInput;
    internal bool IsError;
    internal bool IsSquareRootInput;
}
