using Godot;
using NovelEngine.Data;

namespace NovelEngine
{
    /// <summary>
    /// Manages notification popups - instantiates NotificationItem scenes.
    /// 管理通知弹窗 - 实例化 NotificationItem 场景。
    /// </summary>
    public partial class NotificationManager : Node
    {
        private VBoxContainer container;

        [Export]
        private PackedScene notificationItemScene;

        public override void _Ready()
        {
            container = GetNode<VBoxContainer>("MarginContainer/VBoxContainer");

            // Fall back to EngineConfig path if no scene is assigned in the editor
            // 如果编辑器中未指定场景，则使用 EngineConfig 中的路径
            if (notificationItemScene == null)
            {
                notificationItemScene = GD.Load<PackedScene>(EngineConfig.NotificationItemScene);
                GD.Print($"[NotificationManager] Loaded item scene from config: {EngineConfig.NotificationItemScene}");
            }
        }

        /// <summary>Show a notification with default type / 显示默认类型通知</summary>
        public void Show(string text)
        {
            Show(text, NotificationType.Normal);
        }

        /// <summary>Show a typed notification / 显示指定类型通知</summary>
        public void Show(string text, NotificationType type)
        {
            NotificationItem item = notificationItemScene.Instantiate<NotificationItem>();
            container.AddChild(item);
            item.Initialize(text, type);
        }
    }
}
