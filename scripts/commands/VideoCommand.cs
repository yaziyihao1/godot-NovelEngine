namespace NovelEngine.Commands
{
    /// <summary>
    /// Command: Play a video file.
    /// 播放视频文件。
    /// Usage: @video video_name [wait]
    /// </summary>
    public class VideoCommand : ScriptCommand
    {
        /// <summary>Video file name (without extension) / 视频文件名（不含扩展名）</summary>
        public string VideoName { get; }
        /// <summary>Whether to block execution until video finishes / 是否等待视频播放完毕</summary>
        public bool Wait { get; }

        public VideoCommand(string videoName, bool wait = false)
        {
            VideoName = videoName;
            Wait = wait;
        }
    }
}
