using Core.Models;
using System.Collections.ObjectModel;
namespace Core.Services;

public class CalcService : ICalc
{
    private Calc calculator = new();
    private ObservableCollection<Note> _history = new();
    private ObservableCollection<MemoryItem> _memory= new();
    public IEnumerable<Note> History => _history;
    public IEnumerable<MemoryItem> Memory => _memory;
    public bool HasMemory => _memory.Count > 0;
    public string Display => calculator.Display;
    public string Expression => BuildExpression();

    public void ServiceHistoryInput(Note note)
    {
        calculator = new Calc
        {
            Display = note.State.Display,
            FirstOperand = note.State.FirstOperand,
            PrevOperand = note.State.PrevOperand,
            PrevFirstOperand = note.State.PrevFirstOperand,
            Operation = note.State.Operation,
            PrevOperation = note.State.PrevOperation,
            IsStartInput = note.State.IsStartInput,
            IsEquallyInput = note.State.IsEquallyInput,
            IsError = note.State.IsError,
            IsSquareRootInput = note.State.IsSquareRootInput
        };
    }

    public void ServiceInput(InputEnum inputEnum)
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
                calculator.IsSquareRootInput = false;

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
                if (calculator.IsError == true)
                {
                    break;
                }
                calculator.IsSquareRootInput = false;

                if (calculator.IsEquallyInput == true)
                {
                    calculator.IsEquallyInput = false;
                    calculator.FirstOperand = Convert.ToDouble(calculator.Display);
                }
                else if (calculator.IsStartInput && calculator.FirstOperand != null)
                {
                }
                else if (calculator.FirstOperand == null)
                {
                    calculator.FirstOperand = GetCurrentValue();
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
                calculator.IsSquareRootInput = false;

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
                    string historyExpression = calculator.Display + calculator.PrevOperation.Value.GetDescription() + calculator.PrevOperand.Value.ToString() + "=";
                    calculator.PrevFirstOperand = Convert.ToDouble(calculator.Display);
                    calculator.Display = repeated.Value.ToString();
                    _history.Insert(0, new Note(historyExpression, repeated.Value.ToString(), calculator));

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
                    string historyExpression = BuildExpression() + calculator.Display + "=";
                    calculator.PrevOperation = calculator.Operation;
                    calculator.PrevOperand = Convert.ToDouble(calculator.Display);
                    calculator.PrevFirstOperand = calculator.FirstOperand;
                    calculator.Display = result.Value.ToString();
                    calculator.Operation = null;
                    calculator.IsEquallyInput = true;
                    calculator.IsStartInput = true;
                    _history.Insert(0, new Note(historyExpression, result.Value.ToString(), calculator));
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

            case InputEnum.SquareRoot:
                if (calculator.IsError == true)
                {
                    break;
                }

                double numberToRoot = 0;
                if (calculator.IsStartInput == true && calculator.FirstOperand.HasValue)
                {
                    numberToRoot = calculator.FirstOperand.Value;
                    calculator.PrevFirstOperand = numberToRoot;
                    calculator.IsSquareRootInput = true;

                    calculator.Display = Math.Sqrt(numberToRoot).ToString();
                    calculator.FirstOperand = Math.Sqrt(numberToRoot);
                }
                else
                {
                    numberToRoot = Convert.ToDouble(calculator.Display);
                    if (numberToRoot < 0)
                    {
                        calculator.IsError = true;
                        break;
                    }

                    calculator.PrevFirstOperand = numberToRoot;
                    calculator.IsSquareRootInput = true;

                    calculator.Display = Math.Sqrt(numberToRoot).ToString();
                }
                calculator.IsStartInput = false;
                calculator.IsEquallyInput = true;
                break;

            case InputEnum.Decimal:
                if (calculator.IsError == true)
                {
                    break;
                }
                calculator.IsSquareRootInput = false;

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
                calculator.IsSquareRootInput = false;
                break;

            case InputEnum.RemoveEntry:
                calculator.Display = "0";
                calculator.IsEquallyInput = false;
                calculator.IsError = false;
                calculator.IsSquareRootInput = false;
                break;

            case InputEnum.RemoveLast:
                if (calculator.IsError == true || calculator.IsStartInput == true || calculator.IsEquallyInput == true)
                {
                    break;
                }
                calculator.IsSquareRootInput = false;

                if (calculator.Display.Length > 0)
                {
                    calculator.Display = calculator.Display.Substring(0, calculator.Display.Length - 1);
                }
                if (calculator.Display == "" || calculator.Display == "-")
                {
                    calculator.Display = "0";
                }
                break;

            case InputEnum.MemoryClear:
                _memory.Clear();
                break;

            case InputEnum.MemoryRecall:
                if (_memory.Count == 0)
                {
                    break;
                }
                calculator.Display = _memory[0].Display;
                if (calculator.IsEquallyInput == true)
                {
                    calculator.IsStartInput = true;
                    calculator.IsEquallyInput = false;
                    calculator.FirstOperand = null;
                    calculator.PrevOperation = null;
                    calculator.PrevOperand = null;
                    calculator.PrevFirstOperand = null;
                }
                else
                {
                    calculator.IsEquallyInput = false;
                    calculator.IsStartInput = true;
                }
                break;

            case InputEnum.MemoryAdd:
                if (_memory.Count == 0)
                    _memory.Add(new MemoryItem(GetCurrentValue()));
                else
                    _memory[0].Value += GetCurrentValue();
                break;

            case InputEnum.MemorySubtract:
                if (_memory.Count == 0)
                    _memory.Add(new MemoryItem(-GetCurrentValue()));
                else
                    _memory[0].Value -= GetCurrentValue();
                break;

            case InputEnum.MemoryStore:
                calculator.IsStartInput = true;
                _memory.Insert(0, new MemoryItem(GetCurrentValue()));
                break;

            default:
                throw new InvalidOperationException();
        }
    }

    private double GetCurrentValue()
    {
        if (double.TryParse(calculator.Display.Replace(',', '.'),
            System.Globalization.NumberStyles.Any,
            System.Globalization.CultureInfo.InvariantCulture, out var v))
            return v;
        return 0;
    }

    public void ServiceMemoryUse(MemoryItem item)
    {
        calculator.Display = item.Display;
        if(calculator.IsEquallyInput == true)
        {
            calculator.IsStartInput = true;
            calculator.IsEquallyInput = false;
            calculator.FirstOperand = null;
            calculator.PrevOperation = null;
            calculator.PrevOperand = null;
            calculator.PrevFirstOperand = null;
        }
        else
        {
            calculator.IsStartInput = true;
        }
    }

    public void ServiceMemoryAddItem(MemoryItem item)
    {
        int i = _memory.IndexOf(item);
        if (i < 0)
        {
            return;
        }
        item.Value += GetCurrentValue();
    }

    public void ServiceMemorySubtractItem(MemoryItem item)
    {
        int i = _memory.IndexOf(item);
        if (i < 0)
        {
            return;
        }
        item.Value -= GetCurrentValue();
    }

    public void ServiceMemoryDeleteItem(MemoryItem item)
    {
        _memory.Remove(item);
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
        if (calculator.IsSquareRootInput == true)
        {
            return "√(" + calculator.PrevFirstOperand?.ToString() + ")";
        }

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