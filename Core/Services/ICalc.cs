using Core.Models;

namespace Core.Services;

public interface ICalc
{
    public void InputNumber(int input);

    public void InputOperation(Operation operation);

    public void InputDot();

    public void InputEquall();

    public void RemoveLast();

    public void RemoveAll();

    public void RemoveEntry();

    public void ChangeSign();

    public CalcState GetState();
}
