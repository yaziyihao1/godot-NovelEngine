namespace NovelEngine.Commands
{
    /// <summary>
    /// Command: Conditional branch - if statement.
    /// 条件分支 - if语句。
    /// Usage: @if variable_name operator value
    /// Supported operators: ==, !=, >, <, >=, <=
    /// </summary>
    public class IfCommand : ScriptCommand
    {
        public string VariableName { get; }
        public string Operator { get; }
        public object Value { get; }

        public IfCommand(string variableName, string op, object value)
        {
            VariableName = variableName;
            Operator = op;
            Value = value;
        }
    }
}
