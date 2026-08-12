using Godot;

namespace NovelEngine
{
    /// <summary>
    /// Manages video playback via VideoStreamPlayer.
    /// 通过 VideoStreamPlayer 管理视频播放。
    /// </summary>
    public partial class VideoManager : Node
    {
        private VideoStreamPlayer player;

        public override void _Ready()
        {
            player = GetNode<VideoStreamPlayer>("VideoPlayer");
            GD.Print("[VideoManager] Ready");
        }

        /// <summary>Play a video by name (without extension) / 按文件名播放视频（不含扩展名）</summary>
        public void PlayVideo(string name)
        {
            string path = $"{EngineConfig.VideoDirectory}{name}{EngineConfig.VideoExtension}";

            VideoStream stream = GD.Load<VideoStream>(path);
            if (stream == null)
            {
                GD.PrintErr($"[VideoManager] Video not found: {path}");
                return;
            }

            player.Stream = stream;
            player.Play();
            GD.Print($"[VideoManager] Playing: {name}");
        }

        public void StopVideo()
        {
            player.Stop();
        }

        public void HideVideo()
        {
            player.Hide();
        }

        public void ShowVideo()
        {
            player.Show();
        }
    }
}
