namespace NovelEngine.Commands
{
    /// <summary>
    /// Command: Label marker used as a jump/call target.
    /// 标签标记，用作跳转/调用目标。
    /// Usage: @label label_name
    /// </summary>
    public class LabelCommand : ScriptCommand
    {
        public string LabelName { get; }

        public LabelCommand(string labelName)
        {
            LabelName = labelName;
        }
    }
}
