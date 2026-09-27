using Core.Models;

namespace Core.Services;

public class CalcService :ICalc
{
    private Calc calculator = new();
    private void CountResult(Operation operation)
    {
        switch (operation) 
        {
            case Operation.Addition:
                calculator.CollectedValue = calculator.CollectedValue + calculator.CurrentValue;
                break;
            case Operation.Subtraction:
                calculator.CollectedValue = calculator.CollectedValue - calculator.CurrentValue;
                break;
            case Operation.Multiplication:
                calculator.CollectedValue = calculator.CollectedValue * calculator.CurrentValue;
                break;
            case Operation.Division:
                if(calculator.CurrentValue== 0)
                {
                    calculator.IsError = true;
                    break;
                }
                calculator.CollectedValue = calculator.CollectedValue / calculator.CurrentValue;
                break;
            default:
                return;
        }
    }

    public void InputNumber(int input)
    {
        if(calculator.IsError == true)
        {
            return;
        }
        else if(calculator.IsEquallyInput == true || calculator.IsStartInput == true)
        {
            calculator.CurrentValue= input;
            calculator.IsStartInput = false;
            calculator.IsEquallyInput = false;
            calculator.ValuesAfterDot = 0;
            calculator.IsDotInput = false;
        }
        else if(calculator.IsDotInput == true)
        {
            calculator.ValuesAfterDot += 1;
            calculator.CurrentValue+= input / (decimal) Math.Pow(10, calculator.ValuesAfterDot);
        }
        else
        {
            calculator.CurrentValue= calculator.CurrentValue* 10 + input;
        }
    }

    public void InputOperation(Operation operation)
    {
        if (calculator.IsError == true)
        {
            return;
        }
        else if (calculator.CurrentOperation == Operation.None && calculator.IsStartInput == false && calculator.IsEquallyInput == false)
        {
            calculator.CollectedValue =calculator.CurrentValue;
            calculator.CurrentOperation = operation;
        }
        else if(calculator.IsEquallyInput == true || calculator.IsStartInput == true)
        {
            calculator.CurrentOperation = operation;
        }
        else if (calculator.CurrentOperation != Operation.None && calculator.IsStartInput == false && calculator.IsEquallyInput == false)
        {
            CountResult(calculator.CurrentOperation);
            calculator.CurrentValue= 0;
            calculator.CurrentOperation = operation;
        }
        calculator.IsStartInput = true;
        calculator.IsEquallyInput = false;
        calculator.IsDotInput = false;
        calculator.ValuesAfterDot = 0;
    }

    public void InputDot()
    {
        if (calculator.IsError == true || calculator.IsDotInput == true)
        {
            return;
        }
        else if (calculator.IsEquallyInput || calculator.IsStartInput == true)
        {
            calculator.CurrentValue= 0;
            calculator.IsEquallyInput = false;
            calculator.IsStartInput = false;
            calculator.ValuesAfterDot = 0;
        }
        calculator.IsDotInput= true;
    }

    public void InputEquall()
    {
        if (calculator.IsError == true)
        {
            return;
        }
        else if (calculator.IsEquallyInput == true)
        {
            calculator.CurrentValue= calculator.PrevCollectedValue;
            calculator.PrevFirstOperand = calculator.CollectedValue;
            CountResult(calculator.PrevOperation);
            calculator.CurrentValue= calculator.CollectedValue;
        }
        else 
        {
            if (calculator.CurrentOperation == Operation.None)
            {
                return;
            }
            calculator.PrevOperation = calculator.CurrentOperation;
            calculator.PrevCollectedValue = calculator.CurrentValue;
            calculator.PrevFirstOperand = calculator.CollectedValue;
            CountResult(calculator.CurrentOperation);
            calculator.CurrentValue= calculator.CollectedValue;
            calculator.CurrentOperation = Operation.None;
            calculator.IsStartInput = true;
            calculator.IsEquallyInput = true;
            calculator.IsDotInput = false;
            calculator.ValuesAfterDot = 0;
        }
    }

    public void RemoveLast()
    {
        if (calculator.IsError == true || calculator.IsStartInput == true)
        {
            return;
        }
        else if (calculator.IsDotInput == true)
        {
            if (calculator.ValuesAfterDot > 0)
            {
                calculator.ValuesAfterDot -= 1;
                calculator.CurrentValue= Math.Floor(calculator.CurrentValue* (decimal)Math.Pow(10, calculator.ValuesAfterDot)) / (decimal)Math.Pow(10, calculator.ValuesAfterDot);
            }
            else if (calculator.ValuesAfterDot == 0)
            {
                calculator.ValuesAfterDot = 0;
                calculator.IsDotInput = false;
            }
        }
        else
        {
            calculator.CurrentValue= Math.Floor(calculator.CurrentValue/ 10);
        }
    }

    public void RemoveAll()
    {
        calculator.CurrentValue= 0;
        calculator.CollectedValue = 0;
        calculator.PrevCollectedValue = 0;
        calculator.ValuesAfterDot = 0;
        calculator.CurrentOperation = Operation.None;
        calculator.PrevOperation = Operation.None;
        calculator.IsStartInput = false;
        calculator.IsEquallyInput = false;
        calculator.IsDotInput = false;
        calculator.IsError = false;
        calculator.PrevFirstOperand = 0;
    }

    public void RemoveEntry()
    {
        calculator.CurrentValue= 0;
        calculator.ValuesAfterDot = 0;
        calculator.IsStartInput = false;
        calculator.IsEquallyInput = false;
        calculator.IsDotInput = false;
        calculator.IsError = false;
    }

    public void ChangeSign()
    {
        if (calculator.IsError == true)
        {
            return;
        }
        calculator.CurrentValue*= -1;
    }

    public CalcState GetState() {
        return new CalcState(
            BuildDisplay(),
            BuildExxpression()
        );
    }

    private string BuildDisplay()
    {
        if (calculator.IsError == true)
        {
            return "Ошибка";
        }
        else if (calculator.IsDotInput == true && calculator.ValuesAfterDot == 0)
        {
            return calculator.CurrentValue.ToString() + ",";
        }
        else if (calculator.ValuesAfterDot > 0)
        {
            return calculator.CurrentValue.ToString($"F{calculator.ValuesAfterDot}");
        }
        else
        {
            return calculator.CurrentValue.ToString();
        }

    }

    private string BuildExxpression()
    {
        string prevop = OperationToSymbol(calculator.PrevOperation);
        string op = OperationToSymbol(calculator.CurrentOperation);
        if (calculator.IsEquallyInput)
        {
            return calculator.PrevFirstOperand.ToString() +
            prevop +
            calculator.PrevCollectedValue.ToString() +
            "=";
        }
        else
        {
            if (calculator.CurrentOperation == Operation.None)
            {
                return "";
            }
            return calculator.CollectedValue.ToString() + op;
        }
    }

    private string OperationToSymbol(Operation op)
    {
        switch (op)
        {
            case Operation.Addition:
                return "+";
            case Operation.Subtraction:
                return "-";
            case Operation.Multiplication:
                return "*";
            case Operation.Division:
                return "/";
            default:
                return "";
        }
    }
}
