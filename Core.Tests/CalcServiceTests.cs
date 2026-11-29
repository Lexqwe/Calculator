using Core.Models;
using Core.Services;

namespace CoreTests;

[TestClass]
public sealed class CalcServiceTests
{
    private CalcService _calc;
    [TestInitialize]
    public void Init()
    {
        _calc = new CalcService();
    }

    [TestMethod]
    public void Input_Zero_DisplayIsZero()
    {
        _calc.ServiceInput(InputEnum.Zero);
        Assert.AreEqual("0", _calc.Display);
    }

    [TestMethod]
    public void Input_Three_DisplayIs3()
    {
        _calc.ServiceInput(InputEnum.Three);
        Assert.AreEqual("3", _calc.Display);
    }

    [TestMethod]
    public void Input_ThreeTwo_DisplayIs32()
    {
        _calc.ServiceInput(InputEnum.Three);
        _calc.ServiceInput(InputEnum.Two);
        Assert.AreEqual("32", _calc.Display);
    }

    [TestMethod]
    public void Input_12Plus_DisplayIs12()
    {
        _calc.ServiceInput(InputEnum.One);
        _calc.ServiceInput(InputEnum.Two);
        _calc.ServiceInput(InputEnum.Plus);
        Assert.AreEqual("12", _calc.Display);
    }

    [TestMethod]
    public void Input_12Plus34_DisplayIs34()
    {
        _calc.ServiceInput(InputEnum.One);
        _calc.ServiceInput(InputEnum.Two);
        _calc.ServiceInput(InputEnum.Plus);
        _calc.ServiceInput(InputEnum.Three);
        _calc.ServiceInput(InputEnum.Four);
        Assert.AreEqual("34", _calc.Display);
    }

    [TestMethod]
    public void Input_12Plus34Equal_DisplayIs46()
    {
        _calc.ServiceInput(InputEnum.One);
        _calc.ServiceInput(InputEnum.Two);
        _calc.ServiceInput(InputEnum.Plus);
        _calc.ServiceInput(InputEnum.Three);
        _calc.ServiceInput(InputEnum.Four);
        _calc.ServiceInput(InputEnum.Equal);
        Assert.AreEqual("46", _calc.Display);
    }

    [TestMethod]
    public void Input_12Plus34EqualEqual_DisplayIs80()
    {
        _calc.ServiceInput(InputEnum.One);
        _calc.ServiceInput(InputEnum.Two);
        _calc.ServiceInput(InputEnum.Plus);
        _calc.ServiceInput(InputEnum.Three);
        _calc.ServiceInput(InputEnum.Four);
        _calc.ServiceInput(InputEnum.Equal);
        _calc.ServiceInput(InputEnum.Equal);
        Assert.AreEqual("80", _calc.Display);
    }

    [TestMethod]
    public void Input_12Plus34EqualEqualEqual_DisplayIs114()
    {

        _calc.ServiceInput(InputEnum.One);
        _calc.ServiceInput(InputEnum.Two);
        _calc.ServiceInput(InputEnum.Plus);
        _calc.ServiceInput(InputEnum.Three);
        _calc.ServiceInput(InputEnum.Four);
        _calc.ServiceInput(InputEnum.Equal);
        _calc.ServiceInput(InputEnum.Equal);
        _calc.ServiceInput(InputEnum.Equal);
        Assert.AreEqual("114", _calc.Display);
    }

    [TestMethod]
    public void Input_12Plus34Plus_DisplayIs46()
    {

        _calc.ServiceInput(InputEnum.One);
        _calc.ServiceInput(InputEnum.Two);
        _calc.ServiceInput(InputEnum.Plus);
        _calc.ServiceInput(InputEnum.Three);
        _calc.ServiceInput(InputEnum.Four);
        _calc.ServiceInput(InputEnum.Plus);
        Assert.AreEqual("46", _calc.Display);
    }

    [TestMethod]
    public void Input_12Plus34Plus56_DisplayIs56()
    {

        _calc.ServiceInput(InputEnum.One);
        _calc.ServiceInput(InputEnum.Two);
        _calc.ServiceInput(InputEnum.Plus);
        _calc.ServiceInput(InputEnum.Three);
        _calc.ServiceInput(InputEnum.Four);
        _calc.ServiceInput(InputEnum.Plus);
        _calc.ServiceInput(InputEnum.Five);
        _calc.ServiceInput(InputEnum.Six);
        Assert.AreEqual("56", _calc.Display);
    }

    [TestMethod]
    public void Input_12Plus34Equal78_DisplayIs78()
    {

        _calc.ServiceInput(InputEnum.One);
        _calc.ServiceInput(InputEnum.Two);
        _calc.ServiceInput(InputEnum.Plus);
        _calc.ServiceInput(InputEnum.Three);
        _calc.ServiceInput(InputEnum.Four);
        _calc.ServiceInput(InputEnum.Equal);
        _calc.ServiceInput(InputEnum.Seven);
        _calc.ServiceInput(InputEnum.Eight);
        Assert.AreEqual("78", _calc.Display);
    }

    [TestMethod]
    public void Input_12Plus34Equal78Minus_DisplayIs78()
    {

        _calc.ServiceInput(InputEnum.One);
        _calc.ServiceInput(InputEnum.Two);
        _calc.ServiceInput(InputEnum.Plus);
        _calc.ServiceInput(InputEnum.Three);
        _calc.ServiceInput(InputEnum.Four);
        _calc.ServiceInput(InputEnum.Equal);
        _calc.ServiceInput(InputEnum.Seven);
        _calc.ServiceInput(InputEnum.Eight);
        _calc.ServiceInput(InputEnum.Minus);
        Assert.AreEqual("78", _calc.Display);
    }

    [TestMethod]
    public void Input_12Plus34Equal78Minus9_DisplayIs9()
    {

        _calc.ServiceInput(InputEnum.One);
        _calc.ServiceInput(InputEnum.Two);
        _calc.ServiceInput(InputEnum.Plus);
        _calc.ServiceInput(InputEnum.Three);
        _calc.ServiceInput(InputEnum.Four);
        _calc.ServiceInput(InputEnum.Equal);
        _calc.ServiceInput(InputEnum.Seven);
        _calc.ServiceInput(InputEnum.Eight);
        _calc.ServiceInput(InputEnum.Minus);
        _calc.ServiceInput(InputEnum.Nine);
        Assert.AreEqual("9", _calc.Display);
    }

    [TestMethod]
    public void Input_12Plus34Equal78Minus9Equal_DisplayIs69()
    {

        _calc.ServiceInput(InputEnum.One);
        _calc.ServiceInput(InputEnum.Two);
        _calc.ServiceInput(InputEnum.Plus);
        _calc.ServiceInput(InputEnum.Three);
        _calc.ServiceInput(InputEnum.Four);
        _calc.ServiceInput(InputEnum.Equal);
        _calc.ServiceInput(InputEnum.Seven);
        _calc.ServiceInput(InputEnum.Eight);
        _calc.ServiceInput(InputEnum.Minus);
        _calc.ServiceInput(InputEnum.Nine);
        _calc.ServiceInput(InputEnum.Equal);
        Assert.AreEqual("69", _calc.Display);
    }

    [TestMethod]
    public void Input_2PlusEqual_DisplayIs4()
    {

        _calc.ServiceInput(InputEnum.Two);
        _calc.ServiceInput(InputEnum.Plus);
        _calc.ServiceInput(InputEnum.Equal);
        Assert.AreEqual("4", _calc.Display);
    }

    [TestMethod]
    public void Input_2DivideZeroEqual_DoesNotThrow()
    {


        _calc.ServiceInput(InputEnum.Two);
        _calc.ServiceInput(InputEnum.Divide);
        _calc.ServiceInput(InputEnum.Zero);
        _calc.ServiceInput(InputEnum.Equal);

        Assert.IsNotNull(_calc.Display);
    }

    [TestMethod]
    public void Input_9SquareRoot_DisplayIs3_ExpressionIsCorrect()
    {


        _calc.ServiceInput(InputEnum.Nine);
        _calc.ServiceInput(InputEnum.SquareRoot);

        Assert.AreEqual("3", _calc.Display);
        Assert.AreEqual("√(9)", _calc.Expression);
    }

    [TestMethod]
    public void Input_16SquareRootPlus_BecomesFirstOperand()
    {


        _calc.ServiceInput(InputEnum.One);
        _calc.ServiceInput(InputEnum.Six);
        _calc.ServiceInput(InputEnum.SquareRoot);
        _calc.ServiceInput(InputEnum.Plus);

        Assert.AreEqual("4", _calc.Display);
        Assert.AreEqual("4+", _calc.Expression);
    }

    [TestMethod]
    public void Input_9SquareRootThen5_StartsNewNumber()
    {


        _calc.ServiceInput(InputEnum.Nine);
        _calc.ServiceInput(InputEnum.SquareRoot);
        _calc.ServiceInput(InputEnum.Five);

        Assert.AreEqual("5", _calc.Display);
        Assert.AreEqual("", _calc.Expression);
    }

    [TestMethod]
    public void Input_2SquareRoot_DisplayStartsWith1Point41()
    {


        _calc.ServiceInput(InputEnum.Two);
        _calc.ServiceInput(InputEnum.SquareRoot);


        Assert.IsTrue(_calc.Display.StartsWith("1,41") || _calc.Display.StartsWith("1.41"));
    }

    [TestMethod]
    public void Input_NegativeSquareRoot_ShowsError()
    {


        _calc.ServiceInput(InputEnum.Nine);
        _calc.ServiceInput(InputEnum.ChangeSign);
        _calc.ServiceInput(InputEnum.SquareRoot); 

        Assert.IsNotNull(_calc.Display);
        _calc.ServiceInput(InputEnum.Five);
        Assert.AreNotEqual("5", _calc.Display);
    }

    [TestMethod]
    public void Input_9PlusSquareRoot_WorksAsExpected()
    {


        _calc.ServiceInput(InputEnum.Nine);
        _calc.ServiceInput(InputEnum.Plus);      
        _calc.ServiceInput(InputEnum.SquareRoot);

        Assert.AreEqual("3", _calc.Display);
        Assert.AreEqual("√(9)", _calc.Expression);
    }

    //Память

    [TestMethod]
    public void Input_MemoryStore_AddsToMemory()
    {

        _calc.ServiceInput(InputEnum.Five);
        _calc.ServiceInput(InputEnum.MemoryStore);

        Assert.AreEqual(1, _calc.Memory.Count());
        Assert.AreEqual(5, _calc.Memory.First().Value);
    }

    [TestMethod]
    public void Input_MemoryClear_EmptiesMemory()
    {

        _calc.ServiceInput(InputEnum.Five);
        _calc.ServiceInput(InputEnum.MemoryStore);
        _calc.ServiceInput(InputEnum.MemoryClear);

        Assert.AreEqual(0, _calc.Memory.Count());
    }

    [TestMethod]
    public void Input_MemoryAdd_NonEmpty_AddsToLast()
    {
        var calc = new CalcService();
        calc.ServiceInput(InputEnum.Five);
        calc.ServiceInput(InputEnum.MemoryStore);
        calc.ServiceInput(InputEnum.Three);
        calc.ServiceInput(InputEnum.MemoryAdd);

        Assert.AreEqual(1, calc.Memory.Count());
        Assert.AreEqual(8, calc.Memory.First().Value);
    }

    [TestMethod]
    public void Input_MemorySubtract_NonEmpty_SubtractsFromLast()
    {
        var calc = new CalcService();
        calc.ServiceInput(InputEnum.Five);
        calc.ServiceInput(InputEnum.MemoryStore);
        calc.ServiceInput(InputEnum.Three);
        calc.ServiceInput(InputEnum.MemorySubtract);

        Assert.AreEqual(1, calc.Memory.Count());
        Assert.AreEqual(2, calc.Memory.First().Value);
    }

    [TestMethod]
    public void Input_MemoryRecall_SetsDisplay()
    {
        var calc = new CalcService();
        calc.ServiceInput(InputEnum.Seven);
        calc.ServiceInput(InputEnum.MemoryStore);
        calc.ServiceInput(InputEnum.One);
        calc.ServiceInput(InputEnum.MemoryRecall);

        Assert.AreEqual("7", calc.Display);
    }

    [TestMethod]
    public void ServiceMemoryAddItem_AddsCurrentValueToItem()
    {
        _calc.ServiceInput(InputEnum.Five);
        _calc.ServiceInput(InputEnum.MemoryStore);
        var item = _calc.Memory.First();
        _calc.ServiceInput(InputEnum.Three);

        _calc.ServiceMemoryAddItem(item);

        Assert.AreEqual(8, _calc.Memory.First().Value);
    }

    [TestMethod]
    public void ServiceMemorySubtractItem_SubtractsCurrentValueFromItem()
    {
        _calc.ServiceInput(InputEnum.Five);
        _calc.ServiceInput(InputEnum.MemoryStore);
        var item = _calc.Memory.First();
        _calc.ServiceInput(InputEnum.Three);

        _calc.ServiceMemorySubtractItem(item);

        Assert.AreEqual(2, _calc.Memory.First().Value);
    }

    [TestMethod]
    public void ServiceMemoryDeleteItem_RemovesItem()
    {
        _calc.ServiceInput(InputEnum.Five);
        _calc.ServiceInput(InputEnum.MemoryStore);
        var item = _calc.Memory.First();

        _calc.ServiceMemoryDeleteItem(item);

        Assert.AreEqual(0, _calc.Memory.Count());
    }

    //История
    [TestMethod]
    public void History_EmptyInitially()
    {
        Assert.AreEqual(0, _calc.History.Count());
    }

    [TestMethod]
    public void Equal_AddsHistoryEntry()
    {
        _calc.ServiceInput(InputEnum.One);
        _calc.ServiceInput(InputEnum.Plus);
        _calc.ServiceInput(InputEnum.Two);
        _calc.ServiceInput(InputEnum.Equal);

        Assert.AreEqual(1, _calc.History.Count());
        Assert.AreEqual("1+2=", _calc.History.First().Expression);
        Assert.AreEqual("3", _calc.History.First().Display);
    }

    [TestMethod]
    public void Equal_MultipleEntries_KeepsOrder()
    {
        _calc.ServiceInput(InputEnum.One);
        _calc.ServiceInput(InputEnum.Plus);
        _calc.ServiceInput(InputEnum.Two);
        _calc.ServiceInput(InputEnum.Equal);
        _calc.ServiceInput(InputEnum.Three);
        _calc.ServiceInput(InputEnum.Plus);
        _calc.ServiceInput(InputEnum.Four);
        _calc.ServiceInput(InputEnum.Equal);

        Assert.AreEqual(2, _calc.History.Count());
        Assert.AreEqual("1+2=", _calc.History.Last().Expression);
        Assert.AreEqual("3+4=", _calc.History.First().Expression);
    }

    [TestMethod]
    public void ServiceHistoryInput_RestoresDisplay()
    {
        _calc.ServiceInput(InputEnum.One);
        _calc.ServiceInput(InputEnum.Plus);
        _calc.ServiceInput(InputEnum.Two);
        _calc.ServiceInput(InputEnum.Equal);
        var note = _calc.History.First();

        _calc.ServiceInput(InputEnum.Seven);
        _calc.ServiceHistoryInput(note);

        Assert.AreEqual(note.Display, _calc.Display);
    }
}