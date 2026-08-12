using System;

namespace NovelEngine
{
    /// <summary>
    /// A single countdown timer with wall-clock timing.
    /// 单个倒计时器，基于系统时钟。
    /// </summary>
    public class GameTimer
    {
        public string Name;
        /// <summary>Duration in seconds / 持续时间（秒）</summary>
        public float Duration;
        /// <summary>Remaining time when paused / 暂停时保存的剩余时间</summary>
        public float Time;
        /// <summary>End timestamp in milliseconds / 结束时间戳（毫秒）</summary>
        public ulong EndTime;
        /// <summary>Whether the timer is running / 是否正在运行</summary>
        public bool Running;
        /// <summary>Whether the timer is visible in UI / 是否在UI中显示</summary>
        public bool Visible;

        /// <summary>Fired when the timer reaches zero / 计时归零时触发</summary>
        public event Action<GameTimer> OnTimerEnd;

        public GameTimer(string name, float time)
        {
            Name = name;
            Duration = time;
            Time = time;
            EndTime = 0;
            Running = false;
            Visible = false;
        }

        /// <summary>Get remaining time in seconds / 获取剩余时间（秒）</summary>
        public float GetRemainTime()
        {
            if (!Running)
                return Time;

            ulong now = Godot.Time.GetTicksMsec();
            float remain = (EndTime - now) / 1000f;
            return remain <= 0 ? 0 : remain;
        }

        /// <summary>Get remaining time as MM:SS string / 获取剩余时间格式化为MM:SS</summary>
        public string GetTimeText()
        {
            int totalSeconds = (int)GetRemainTime();
            int minutes = totalSeconds / 60;
            int seconds = totalSeconds % 60;
            return $"{minutes:00}:{seconds:00}";
        }

        /// <summary>
        /// Update per frame. Returns true if timer has expired.
        /// 每帧更新。返回是否计时结束。
        /// </summary>
        public bool Update()
        {
            if (!Running)
                return false;

            if (GetRemainTime() <= 0)
            {
                Time = 0;
                Running = false;
                OnTimerEnd?.Invoke(this);
                return true;
            }

            return false;
        }
    }
}
