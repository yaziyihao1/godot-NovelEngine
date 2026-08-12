using System.Threading.Tasks;
using Godot;
using NovelEngine.Data;

namespace NovelEngine
{
    /// <summary>
    /// A single notification popup with slide-in animation and auto-dismiss.
    /// 单个通知弹窗：具有滑入动画和自动消失功能。
    /// </summary>
    public partial class NotificationItem : Control
    {
        private Panel panel;
        private TextureRect icon;
        private RichTextLabel textLabel;

        public override void _Ready()
        {
            panel = GetNode<Panel>("Panel");
            icon = GetNode<TextureRect>("Panel/MarginContainer/HBoxContainer/Icon");
            textLabel = GetNode<RichTextLabel>("Panel/MarginContainer/HBoxContainer/Text");
        }

        /// <summary>
        /// Initialize and display the notification.
        /// 初始化并显示通知。
        /// </summary>
        public void Initialize(string text, NotificationType type)
        {
            textLabel.Text = text;
            ApplyType(type);
            PlayEnterAnimation();
            AutoRemove();
        }

        /// <summary>Slide-in from left / 从左侧滑入</summary>
        private void PlayEnterAnimation()
        {
            panel.Position = new Vector2(-400, 0);
            Tween tween = CreateTween();
            tween.SetEase(Tween.EaseType.Out);
            tween.SetTrans(Tween.TransitionType.Cubic);
            tween.TweenProperty(panel, "position", Vector2.Zero, 1.5f);
        }

        /// <summary>Auto-dismiss after 7 seconds / 7秒后自动消失</summary>
        private async void AutoRemove()
        {
            await ToSignal(
                GetTree().CreateTimer(7.0),
                SceneTreeTimer.SignalName.Timeout
            );
            await PlayExitAnimation();
            QueueFree();
        }

        /// <summary>Slide-out to left / 向左侧滑出</summary>
        private async Task PlayExitAnimation()
        {
            Tween tween = CreateTween();
            tween.SetEase(Tween.EaseType.In);
            tween.SetTrans(Tween.TransitionType.Cubic);
            tween.TweenProperty(panel, "position", new Vector2(-400, 0), 0.35f);
            await ToSignal(tween, Tween.SignalName.Finished);
        }

        /// <summary>Color-code the notification by type / 按类型着色</summary>
        private void ApplyType(NotificationType type)
        {
            Color color = type switch
            {
                NotificationType.Evidence => new Color("7ED957"),
                NotificationType.Relationship => new Color("FFD166"),
                NotificationType.Warning => new Color("FF6B6B"),
                NotificationType.System => new Color("6EC6FF"),
                _ => Colors.White
            };

            icon.Modulate = color;
            textLabel.Modulate = color;
        }
    }
}
