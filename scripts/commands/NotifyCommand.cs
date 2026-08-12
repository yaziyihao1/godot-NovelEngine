namespace NovelEngine.Commands
{
    /// <summary>
    /// Command: Show a notification popup.
    /// 显示通知弹窗。
    /// Usage: @notify type text
    /// Types: normal, evidence, relationship, warning, system
    /// </summary>
    public class NotifyCommand : ScriptCommand
    {
        public Data.NotificationType Type { get; }
        public string Text { get; }

        public NotifyCommand(Data.NotificationType type, string text)
        {
            Type = type;
            Text = text;
        }
    }
}
