namespace NovelEngine.Commands
{
    /// <summary>
    /// Command: Unconditional jump to a label.
    /// 无条件跳转到指定标签。
    /// Usage: @jump label_name
    /// </summary>
    public class JumpCommand : ScriptCommand
    {
        public string TargetLabel { get; }

        public JumpCommand(string targetLabel)
        {
            TargetLabel = targetLabel;
        }
    }
}
