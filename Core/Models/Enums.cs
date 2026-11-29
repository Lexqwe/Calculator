using System.ComponentModel;
using System.Reflection;

namespace Core.Models;

public enum InputEnum
{
    [Description("0")] 
    Zero,
    [Description("1")] 
    One,
    [Description("2")] 
    Two,
    [Description("3")] 
    Three,
    [Description("4")] 
    Four,
    [Description("5")] 
    Five,
    [Description("6")] 
    Six,
    [Description("7")] 
    Seven,
    [Description("8")] 
    Eight,
    [Description("9")] 
    Nine,
    [Description(",")]
    Decimal,
    [Description("+")] 
    Plus,
    [Description("-")] 
    Minus,
    [Description("*")]
    Multiply,
    [Description("/")] 
    Divide,
    [Description("=")] 
    Equal,
    [Description("±")]
    ChangeSign,
    [Description("√")] 
    SquareRoot,
    [Description("C")]
    RemoveAll,
    [Description("CE")]
    RemoveEntry,
    [Description("←")]
    RemoveLast,
    [Description("MC")]
    MemoryClear,
    [Description("MR")]
    MemoryRecall,
    [Description("M+")]
    MemoryAdd,
    [Description("M-")]
    MemorySubtract,
    [Description("MS")]
    MemoryStore
}

public static class EnumExtensions
{
    public static string GetDescription(this InputEnum value)
    {
        var field = value.GetType().GetField(value.ToString());
        var attribute = field?.GetCustomAttribute<DescriptionAttribute>();
        return attribute?.Description ?? value.ToString();
    }
}

public enum ExpressionEnum
{
    historyExpression,
    historyExpressionIsEquallyTrue,
    IsEquallyInput,
    IsSquareRoot
}