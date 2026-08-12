namespace NovelEngine.Commands
{
    /// <summary>
    /// Command: Set a game variable.
    /// 设置游戏变量。
    /// Usage: @set variable_name=value
    /// Supports bool, int, float, string values.
    /// </summary>
    public class SetCommand : ScriptCommand
    {
        public string Name { get; }
        public object Value { get; }

        public SetCommand(string name, object value)
        {
            Name = name;
            Value = value;
        }
    }
}
