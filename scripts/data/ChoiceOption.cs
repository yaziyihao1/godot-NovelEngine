namespace NovelEngine.Data
{
    /// <summary>
    /// Represents a single choice option in a branching dialogue.
    /// 表示分支对话中的一个选项。
    /// </summary>
    public class ChoiceOption
    {
        /// <summary>
        /// Text displayed to the player.
        /// 显示给玩家的选项文字。
        /// </summary>
        public string Text { get; }

        /// <summary>
        /// Target label ID for jumping when this option is selected.
        /// 选择此选项后跳转的目标标签ID。
        /// </summary>
        public string Id { get; }

        public ChoiceOption(string text, string id)
        {
            Text = text;
            Id = id;
        }
    }
}
