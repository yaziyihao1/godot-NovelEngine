namespace NovelEngine.Commands
{
    /// <summary>
    /// Command: Change the background image.
    /// 切换背景图片。
    /// Usage: @bg background_name
    /// </summary>
    public class BackgroundCommand : ScriptCommand
    {
        /// <summary>Background file name (without extension) / 背景文件名（不含扩展名）</summary>
        public string BackgroundName { get; }

        public BackgroundCommand(string backgroundName)
        {
            BackgroundName = backgroundName;
        }
    }
}
