namespace NovelEngine.Commands
{
    /// <summary>
    /// Command: Set CV volume in decibels.
    /// 设置角色语音音量（分贝）。
    /// Usage: @volumecv value
    /// </summary>
    public class VolumeCvCommand : ScriptCommand
    {
        /// <summary>Volume in dB / 音量（分贝）</summary>
        public float VolumeDb { get; }

        public VolumeCvCommand(float volumeDb)
        {
            VolumeDb = volumeDb;
        }
    }
}
