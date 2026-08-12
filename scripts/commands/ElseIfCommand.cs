namespace NovelEngine.Commands
{
    /// <summary>
    /// Command: Conditional branch - else if statement.
    /// 条件分支 - else if语句。
    /// Usage: @elseif variable_name operator value
    /// </summary>
    public class ElseIfCommand : ScriptCommand
    {
        public string VariableName { get; }
        public string Operator { get; }
        public object Value { get; }

        public ElseIfCommand(string variableName, string op, object value)
        {
            VariableName = variableName;
            Operator = op;
            Value = value;
        }
    }
}
