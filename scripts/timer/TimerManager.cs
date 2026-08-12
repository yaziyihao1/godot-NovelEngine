using System.Collections.Generic;
using Godot;

namespace NovelEngine
{
    /// <summary>
    /// Manages up to 5 named countdown timers.
    /// 管理最多5个命名倒计时器。
    /// Emits TimerDisplayChanged and TimerExpired signals.
    /// </summary>
    public partial class TimerManager : Node
    {
        private const int MaxTimers = 5;
        private Dictionary<string, GameTimer> timers = new();
        private string currentDisplayName = "";

        /// <summary>Emitted when the displayed timer changes / 显示计时器变化时触发</summary>
        [Signal]
        public delegate void TimerDisplayChangedEventHandler(string timerName, bool visible);

        /// <summary>Emitted when a timer expires / 计时器到期时触发</summary>
        [Signal]
        public delegate void TimerExpiredEventHandler(string timerName);

        public override void _Process(double delta)
        {
            foreach (var timer in timers.Values)
            {
                if (timer.Update())
                {
                    GD.Print($"[TimerManager] Timer expired: {timer.Name}");
                    if (timer.Name == currentDisplayName)
                    {
                        currentDisplayName = "";
                        EmitSignal(SignalName.TimerDisplayChanged, "", false);
                    }
                    EmitSignal(SignalName.TimerExpired, timer.Name);
                }
            }
        }

        /// <summary>Create a new timer (automatically shown) / 创建新计时器（自动显示）</summary>
        public bool CreateTimer(string name, float time)
        {
            if (timers.Count >= MaxTimers)
            {
                GD.PrintErr($"[TimerManager] Max timers reached ({MaxTimers}), cannot create: {name}");
                return false;
            }

            if (timers.ContainsKey(name))
            {
                GD.PrintErr($"[TimerManager] Timer already exists: {name}");
                return false;
            }

            GameTimer timer = new GameTimer(name, time);
            timers.Add(name, timer);
            currentDisplayName = name;
            timer.Visible = true;
            EmitSignal(SignalName.TimerDisplayChanged, name, true);

            GD.Print($"[TimerManager] Created timer: {name} ({time}s)");
            return true;
        }

        public void Start(string name)
        {
            if (!timers.TryGetValue(name, out GameTimer timer))
            {
                GD.PrintErr($"[TimerManager] Timer not found: {name}");
                return;
            }
            timer.EndTime = Time.GetTicksMsec() + (ulong)(timer.Time * 1000);
            timer.Running = true;
            GD.Print($"[TimerManager] Started: {name}");
        }

        public void Stop(string name)
        {
            if (!timers.TryGetValue(name, out GameTimer timer))
                return;
            timer.Time = timer.GetRemainTime();
            timer.Running = false;
            GD.Print($"[TimerManager] Stopped: {name}");
        }

        /// <summary>Add or subtract time (+/- seconds) / 增减时间</summary>
        public void AddTime(string name, float value)
        {
            if (!timers.TryGetValue(name, out GameTimer timer))
                return;

            float newTime = timer.GetRemainTime() + value;
            if (newTime < 0)
                newTime = 0;

            timer.Time = newTime;
            if (timer.Running)
                timer.EndTime = Time.GetTicksMsec() + (ulong)(newTime * 1000);

            GD.Print($"[TimerManager] {name} time adjusted: {value:+0.0;-0.0}s -> {newTime}s");
        }

        public void DeleteTimer(string name)
        {
            if (name == currentDisplayName)
            {
                currentDisplayName = "";
                EmitSignal(SignalName.TimerDisplayChanged, "", false);
            }
            timers.Remove(name);
            GD.Print($"[TimerManager] Deleted: {name}");
        }

        public void Show(string name)
        {
            if (!timers.ContainsKey(name))
            {
                GD.PrintErr($"[TimerManager] Timer not found: {name}");
                return;
            }
            if (currentDisplayName == name)
                return;

            currentDisplayName = name;
            timers[name].Visible = true;
            EmitSignal(SignalName.TimerDisplayChanged, name, true);
            GD.Print($"[TimerManager] Showing: {name}");
        }

        public void Hide(string name)
        {
            if (currentDisplayName != name)
                return;
            currentDisplayName = "";
            EmitSignal(SignalName.TimerDisplayChanged, "", false);
            GD.Print($"[TimerManager] Hidden: {name}");
        }

        public GameTimer GetTimer(string name)
        {
            return timers.TryGetValue(name, out GameTimer timer) ? timer : null;
        }

        public string GetCurrentDisplayName() => currentDisplayName;

        public bool HasTimer(string name) => timers.ContainsKey(name);
    }
}
