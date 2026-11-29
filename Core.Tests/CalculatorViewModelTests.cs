using Core.Models;
using Core.Services;
using Core.ViewModels;

namespace Core.Tests;

[TestClass]
public sealed class CalculatorViewModelTests
{
    private CalcService _calc;
    private CalculatorViewModel _calculatorViewModel;
    [TestInitialize]
    public void Init() 
    { 
        _calc = new CalcService();
        _calculatorViewModel = new CalculatorViewModel(_calc);
    }
    [TestMethod]
    public void InputCommand_UpdatesDisplay()
    {
        _calculatorViewModel.InputCommand.Execute(InputEnum.Three);
        Assert.AreEqual("3", _calculatorViewModel.Display);
    }

    [TestMethod]
    public void InputCommand_UpdatesExpression()
    {
        _calculatorViewModel.InputCommand.Execute(InputEnum.One);
        _calculatorViewModel.InputCommand.Execute(InputEnum.Plus);
        Assert.AreEqual("1+", _calculatorViewModel.Expression);
    }

    [TestMethod]
    public void HistoryInputCommand_UpdatesDisplay()
    {
        _calculatorViewModel.InputCommand.Execute(InputEnum.One);
        _calculatorViewModel.InputCommand.Execute(InputEnum.Plus);
        _calculatorViewModel.InputCommand.Execute(InputEnum.Two);
        _calculatorViewModel.InputCommand.Execute(InputEnum.Equal);
        var note = _calculatorViewModel.History.First();

        _calculatorViewModel.InputCommand.Execute(InputEnum.Seven);
        _calculatorViewModel.HistoryInputCommand.Execute(note);

        Assert.AreEqual(note.Display, _calculatorViewModel.Display);
    }

    [TestMethod]
    public void ToggleMemoryPanelCommand_UpdatesIsMemoryPanelVisible()
    {
        Assert.IsFalse(_calculatorViewModel.IsMemoryPanelVisible);
        _calculatorViewModel.ToggleMemoryPanelCommand.Execute(null);
        Assert.IsTrue(_calculatorViewModel.IsMemoryPanelVisible);
    }

    [TestMethod]
    public void ToggleHistoryPanelCommand_UpdatesIsHistoryPanelVisible()
    {
        Assert.IsFalse(_calculatorViewModel.IsHistoryPanelVisible);
        _calculatorViewModel.ToggleHistoryPanelCommand.Execute(null);
        Assert.IsTrue(_calculatorViewModel.IsHistoryPanelVisible);
    }

    [TestMethod]
    public void MemoryUseCommand_UpdatesDisplay()
    {
        _calculatorViewModel.InputCommand.Execute(InputEnum.Seven);
        _calculatorViewModel.InputCommand.Execute(InputEnum.MemoryStore);
        var item = _calculatorViewModel.Memory.First();

        _calculatorViewModel.InputCommand.Execute(InputEnum.One);
        _calculatorViewModel.MemoryUseCommand.Execute(item);

        Assert.AreEqual("7", _calculatorViewModel.Display);
    }

    [TestMethod]
    public void HasMemory_UpdatesAfterInputMemoryStore()
    {
        Assert.IsFalse(_calculatorViewModel.HasMemory);

        _calculatorViewModel.InputCommand.Execute(InputEnum.Five);
        _calculatorViewModel.InputCommand.Execute(InputEnum.MemoryStore);

        Assert.IsTrue(_calculatorViewModel.HasMemory);
    }

    [TestMethod]
    public void HasMemory_UpdatesAfterInputMemoryClear()
    {
        _calculatorViewModel.InputCommand.Execute(InputEnum.Five);
        _calculatorViewModel.InputCommand.Execute(InputEnum.MemoryStore);

        _calculatorViewModel.InputCommand.Execute(InputEnum.MemoryClear);

        Assert.IsFalse(_calculatorViewModel.HasMemory);
    }
}


