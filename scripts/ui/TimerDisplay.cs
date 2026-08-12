using Godot;

namespace NovelEngine
{
    /// <summary>
    /// Displays a countdown timer UI (MM:SS format).
    /// 显示倒计时器UI（MM:SS格式）。
    /// </summary>
    public partial class TimerDisplay : Node
    {
        private Label label;
        private TextureRect background;
        private TimerManager timerManager;
        private string currentTimerName = "";

        public override void _Ready()
        {
            background = GetNode<TextureRect>("Background");
            label = GetNode<Label>("Background/TimeText");
            timerManager = GetNode<TimerManager>("../TimerManager");

            timerManager.TimerDisplayChanged += OnTimerDisplayChanged;
            SetVisible(false);
        }

        public override void _Process(double delta)
        {
            if (string.IsNullOrEmpty(currentTimerName))
                return;

            GameTimer timer = timerManager.GetTimer(currentTimerName);
            if (timer == null)
            {
                SetVisible(false);
                return;
            }

            label.Text = timer.GetTimeText();
        }

        private void OnTimerDisplayChanged(string timerName, bool visible)
        {
            currentTimerName = timerName;
            SetVisible(visible && !string.IsNullOrEmpty(timerName));
        }

        private void SetVisible(bool visible)
        {
            if (background != null)
                background.Visible = visible;
            if (label != null)
                label.Visible = visible;

            ProcessMode = visible ? ProcessModeEnum.Inherit : ProcessModeEnum.Disabled;
        }
    }
}
