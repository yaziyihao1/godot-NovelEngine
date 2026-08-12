namespace NovelEngine.Data
{
    /// <summary>
    /// Data structure mapping character expressions to sprite file paths.
    /// 角色表情与立绘文件路径的映射。
    /// Users configure portraits via resources/portraits/portraits.json.
    /// </summary>
    public class PortraitData
    {
        /// <summary>
        /// Character ID this portrait belongs to.
        /// 所属角色ID。
        /// </summary>
        public string CharacterId { get; set; } = "";

        /// <summary>
        /// Expression name (e.g., "normal", "happy", "angry").
        /// 表情名称。
        /// </summary>
        public string Expression { get; set; } = "";

        /// <summary>
        /// File path to the portrait image (e.g., "res://resources/sprites/hero/hero_happy.png").
        /// 立绘图片的文件路径。
        /// </summary>
        public string Path { get; set; } = "";
    }
}
