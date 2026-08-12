namespace NovelEngine.Commands
{
    /// <summary>
    /// Command: Set BGM volume in decibels.
    /// 设置背景音乐音量（分贝）。
    /// Usage: @volumebgm value
    /// </summary>
    public class VolumeBgmCommand : ScriptCommand
    {
        /// <summary>Volume in dB / 音量（分贝）</summary>
        public float VolumeDb { get; }

        public VolumeBgmCommand(float volumeDb)
        {
            VolumeDb = volumeDb;
        }
    }
}
