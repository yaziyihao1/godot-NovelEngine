namespace NovelEngine.Commands
{
    /// <summary>
    /// Command: Pause script execution for a duration.
    /// 暂停脚本执行指定秒数。
    /// Usage: @wait seconds
    /// </summary>
    public class WaitCommand : ScriptCommand
    {
        /// <summary>Wait duration in seconds / 等待秒数</summary>
        public float WaitTime { get; }

        public WaitCommand(float waitTime)
        {
            WaitTime = waitTime;
        }
    }
}
