using Godot;

namespace NovelEngine.Managers
{
    /// <summary>
    /// Manages BGM (background music) and CV (character voice) playback.
    /// 管理背景音乐和角色语音的播放。
    /// Requires "BGM" and "CV" AudioStreamPlayer children in the scene.
    /// </summary>
    public partial class AudioManager : Node
    {
        private AudioStreamPlayer bgmPlayer;
        private AudioStreamPlayer cvPlayer;

        public override void _Ready()
        {
            bgmPlayer = GetNode<AudioStreamPlayer>("BGM");
            cvPlayer = GetNode<AudioStreamPlayer>("CV");
        }

        // ==================== BGM / 背景音乐 ====================

        /// <summary>
        /// Play BGM by file name (without extension).
        /// 按文件名播放背景音乐（不含扩展名）。
        /// </summary>
        public void PlayBgm(string bgmName)
        {
            string path = $"{EngineConfig.BgmDirectory}{bgmName}{EngineConfig.BgmExtension}";
            AudioStream stream = GD.Load<AudioStream>(path);

            if (stream == null)
            {
                GD.PrintErr($"[AudioManager] BGM not found: {path}");
                return;
            }

            bgmPlayer.Stream = stream;
            bgmPlayer.Play();
            GD.Print($"[AudioManager] Playing BGM: {bgmName}");
        }

        public void StopBgm()
        {
            bgmPlayer.Stop();
            GD.Print("[AudioManager] BGM stopped");
        }

        public void PauseBgm()
        {
            bgmPlayer.StreamPaused = true;
            GD.Print("[AudioManager] BGM paused");
        }

        public void ResumeBgm()
        {
            bgmPlayer.StreamPaused = false;
            GD.Print("[AudioManager] BGM resumed");
        }

        public void SetBGMVolume(float volumeDb)
        {
            bgmPlayer.VolumeDb = volumeDb;
        }

        public bool IsBGMPlaying()
        {
            return bgmPlayer.Playing;
        }

        // ==================== CV / 角色语音 ====================

        /// <summary>
        /// Play a character voice clip by file ID (without extension).
        /// 按文件ID播放角色语音（不含扩展名）。
        /// </summary>
        public void PlayCV(string cvID)
        {
            string path = $"{EngineConfig.CvDirectory}{cvID}{EngineConfig.CvExtension}";
            AudioStream stream = GD.Load<AudioStream>(path);

            if (stream == null)
            {
                GD.PrintErr($"[AudioManager] CV not found: {path}");
                return;
            }

            cvPlayer.Stream = stream;
            cvPlayer.Play();
            GD.Print($"[AudioManager] Playing CV: {cvID}");
        }

        public void StopCV()
        {
            cvPlayer.Stop();
            GD.Print("[AudioManager] CV stopped");
        }

        public void PauseCV()
        {
            cvPlayer.StreamPaused = true;
            GD.Print("[AudioManager] CV paused");
        }

        public void ResumeCV()
        {
            cvPlayer.StreamPaused = false;
            GD.Print("[AudioManager] CV resumed");
        }

        public void SetCVVolume(float volumeDb)
        {
            cvPlayer.VolumeDb = volumeDb;
        }

        public bool IsCVPlaying()
        {
            return cvPlayer.Playing;
        }
    }
}
