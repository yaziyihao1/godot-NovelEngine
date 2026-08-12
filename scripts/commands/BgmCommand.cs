namespace NovelEngine.Commands
{
    /// <summary>
    /// Command: Play background music.
    /// 播放背景音乐。
    /// Usage: @bgm track_name
    /// </summary>
    public class BgmCommand : ScriptCommand
    {
        /// <summary>BGM file name (without extension) / BGM文件名（不含扩展名）</summary>
        public string BgmName { get; }

        public BgmCommand(string bgmName)
        {
            BgmName = bgmName;
        }
    }
}
