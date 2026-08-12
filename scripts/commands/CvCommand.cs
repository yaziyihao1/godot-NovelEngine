namespace NovelEngine.Commands
{
    /// <summary>
    /// Command: Play a character voice clip.
    /// 播放角色语音。
    /// Usage: @cv voice_id
    /// </summary>
    public class CvCommand : ScriptCommand
    {
        /// <summary>Voice file ID (without extension) / 语音文件ID（不含扩展名）</summary>
        public string CvID { get; }

        public CvCommand(string cvID)
        {
            CvID = cvID;
        }
    }
}
