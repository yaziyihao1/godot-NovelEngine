namespace NovelEngine.Data
{
    /// <summary>
    /// Data structure defining a character in the visual novel.
    /// 视觉小说中的角色数据结构。
    /// Users configure characters via resources/characters/characters.json.
    /// </summary>
    public class CharacterData
    {
        /// <summary>
        /// Unique character ID used in scripts (e.g., "hero", "heroine").
        /// 脚本中使用的唯一角色ID。
        /// </summary>
        public string Id { get; set; } = "";

        /// <summary>
        /// Display name shown in the dialogue box.
        /// 对话框中显示的姓名。
        /// </summary>
        public string Name { get; set; } = "";

        /// <summary>
        /// Path to the dialogue portrait icon (small headshot shown in text box).
        /// 对话头像图标路径（对话框中显示的小头像）。
        /// </summary>
        public string PortraitPath { get; set; } = "";
    }
}
