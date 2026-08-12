namespace NovelEngine.Commands
{
    /// <summary>
    /// Command: Call a subroutine (like jump but pushes return address).
    /// 调用子程序（类似jump但会压入返回地址）。
    /// Usage: @call label_name
    /// </summary>
    public class CallCommand : ScriptCommand
    {
        public string TargetLabel { get; }

        public CallCommand(string targetLabel)
        {
            TargetLabel = targetLabel;
        }
    }
}
