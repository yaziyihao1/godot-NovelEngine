namespace NovelEngine.Commands
{
    /// <summary>
    /// Command: Create or control a countdown timer.
    /// 创建或控制倒计时器。
    /// Usage: @time timer_name action [value]
    /// Actions: create, start, stop, hide, show, +N, -N
    /// </summary>
    public class TimeCommand : ScriptCommand
    {
        public string TimerName { get; }
        public string Action { get; }
        /// <summary>Duration in seconds when creating / 创建时的秒数</summary>
        public float Time { get; }

        /// <summary>Constructor for create action with duration / 创建操作的构造</summary>
        public TimeCommand(string timerName, string action, float time = 0f)
        {
            TimerName = timerName;
            Action = action;
            Time = time;
        }

        /// <summary>Constructor for action-only (start, stop, hide, show, +/-) / 纯操作构造</summary>
        public TimeCommand(string timerName, string action)
        {
            TimerName = timerName;
            Action = action;
            Time = 0f;
        }
    }
}
