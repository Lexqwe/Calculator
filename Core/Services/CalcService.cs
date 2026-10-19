using Core.Models;

namespace Core.Services;

public class CalcService :ICalc
{
    private Calc calculator = new();
    public string Display => calculator.Display;
    public string Expression => BuildExpression();
    public void Input(InputEnum inputEnum)
    {
        switch (inputEnum)
        {
            case InputEnum.Zero:
            case InputEnum.One:
            case InputEnum.Two:
            case InputEnum.Three:
            case InputEnum.Four:
            case InputEnum.Five:
            case InputEnum.Six:
            case InputEnum.Seven:
            case InputEnum.Eight:
            case InputEnum.Nine:
                if (calculator.IsError == true)
                {
                    break;
                }
                if (calculator.IsEquallyInput == true)
                {
                    calculator.IsEquallyInput = false;
                    calculator.PrevOperation = null;
                    calculator.PrevOperand = null;
                    calculator.PrevFirstOperand = null;
                    calculator.IsStartInput = false;
                    calculator.FirstOperand = null;
                    calculator.Display = inputEnum.GetDescription();
                }
                else if (calculator.IsStartInput == true)
                {
                    calculator.IsStartInput = false;
                    calculator.Display = inputEnum.GetDescription();
                }
                else if (calculator.Display == "0")
                {
                    calculator.Display = inputEnum.GetDescription();
                }
                else
                {
                    calculator.Display += inputEnum.GetDescription();
                }
                break;

            case InputEnum.Plus:
            case InputEnum.Minus:
            case InputEnum.Multiply:
            case InputEnum.Divide:
                if (calculator.IsEquallyInput == true)
                {
                    calculator.IsEquallyInput = false;
                    calculator.FirstOperand = Convert.ToDouble(calculator.Display);
                }
                else if (calculator.IsStartInput == true)
                {
                    // замена операции
                }
                else if (calculator.FirstOperand == null)
                {
                    calculator.FirstOperand = Convert.ToDouble(calculator.Display);
                }
                else
                {
                    double? result = CountResult(calculator.Operation, calculator.FirstOperand, Convert.ToDouble(calculator.Display));
                    if (result == null)
                    {
                        calculator.IsError = true;
                        break;
                    }
                    calculator.FirstOperand = result;
                    calculator.Display = result.Value.ToString();
                }
                calculator.Operation = inputEnum;
                calculator.IsStartInput = true;
                break;

            case InputEnum.Equal:
                if (calculator.IsEquallyInput == true)
                {
                    if (calculator.PrevOperation == null || calculator.PrevOperand == null)
                    {
                        break;
                    }
                    double? repeated = CountResult(calculator.PrevOperation, Convert.ToDouble(calculator.Display), calculator.PrevOperand.Value);
                    if (repeated == null)
                    {
                        calculator.IsError = true;
                        break;
                    }
                    calculator.PrevFirstOperand = Convert.ToDouble(calculator.Display);
                    calculator.Display = repeated.Value.ToString();
                }
                else
                {
                    if (calculator.Operation == null || calculator.FirstOperand == null)
                    {
                        break;
                    }
                    double? result = CountResult(calculator.Operation, calculator.FirstOperand, Convert.ToDouble(calculator.Display));
                    if (result == null)
                    {
                        calculator.IsError = true;
                        break;
                    }
                    calculator.PrevOperation = calculator.Operation;
                    calculator.PrevOperand = Convert.ToDouble(calculator.Display);
                    calculator.PrevFirstOperand = calculator.FirstOperand;
                    calculator.Display = result.Value.ToString();
                    calculator.Operation = null;
                    calculator.IsEquallyInput = true;
                    calculator.IsStartInput = true;
                }
                break;

            case InputEnum.ChangeSign:
                if (calculator.IsError == true)
                {
                    break;
                }
                calculator.Display = (-Convert.ToDouble(calculator.Display)).ToString();
             
                if (calculator.IsStartInput == true && calculator.FirstOperand.HasValue)
                {
                    calculator.FirstOperand = -calculator.FirstOperand;
                }
                break;

            case InputEnum.Decimal:
                if (calculator.IsError == true)
                {
                    break;
                }
                if (calculator.IsEquallyInput == true)
                {
                    calculator.IsEquallyInput = false;
                    calculator.PrevOperation = null;
                    calculator.PrevOperand = null;
                    calculator.PrevFirstOperand = null;
                    calculator.IsStartInput = false;
                    calculator.Display = "0,";
                }
                else if (calculator.IsStartInput == true)
                {
                    calculator.IsStartInput = false;
                    calculator.Display = "0,";
                }
                else if (calculator.Display.Contains(",") == true)
                {
                    break;
                }
                else
                {
                    calculator.Display += ",";
                }
                break;

            case InputEnum.RemoveAll:
                calculator.Display = "0";
                calculator.FirstOperand = null;
                calculator.PrevOperand = null;
                calculator.PrevFirstOperand = null;
                calculator.Operation = null;
                calculator.PrevOperation = null;
                calculator.IsStartInput = false;
                calculator.IsEquallyInput = false;
                calculator.IsError = false;
                break;

            case InputEnum.RemoveEntry:
                calculator.Display = "0";
                calculator.IsEquallyInput = false;
                calculator.IsError = false;
                break;

            case InputEnum.RemoveLast:
                if (calculator.IsError == true || calculator.IsStartInput == true || calculator.IsEquallyInput == true)
                {
                    break;
                }
                if (calculator.Display.Length > 0)
                {
                    calculator.Display = calculator.Display.Substring(0, calculator.Display.Length - 1);
                }
                if (calculator.Display == "" || calculator.Display == "-")
                {
                    calculator.Display = "0";
                }
                break;

            case InputEnum.SQRT:
                if (calculator.IsError == true)
                {
                    break;
                }
                calculator.Display = (Math.Pow(Convert.ToDouble(calculator.Display), 0.5)).ToString();
                break;

            default:
                throw new InvalidOperationException();
        }
    }


    private double? CountResult(InputEnum? operation, double? left, double right)
    {
        if (operation == null || left == null)
        {
            return null;
        }
        double a = left.Value;
        double b = right;
        switch (operation)
        {
            case InputEnum.Plus:
                return a + b;
            case InputEnum.Minus:
                return a - b;
            case InputEnum.Multiply:
                return a * b;
            case InputEnum.Divide:
                if (b == 0)
                {
                    return null;
                }
                return a / b;
            default:
                return null;
        }
    }

    private string BuildExpression()
    {
        string op = calculator.Operation?.GetDescription() ?? "";
        string prevop = calculator.PrevOperation?.GetDescription() ?? "";

        if (calculator.IsEquallyInput == true)
        {
            return (calculator.PrevFirstOperand?.ToString() ?? "") +
                   prevop +
                   (calculator.PrevOperand?.ToString() ?? "") +
                   "=";
        }
        else
        {
            if (calculator.Operation == null)
            {
                return "";
            }
            return (calculator.FirstOperand?.ToString() ?? "") + op;
        }
    }
}
