namespace NovelEngine.Commands
{
    /// <summary>
    /// Command: Screen shake effect.
    /// 屏幕震动效果。
    /// Usage: @shake duration intensity
    /// </summary>
    public class ShakeCommand : ScriptCommand
    {
        /// <summary>Duration in seconds / 持续时间（秒）</summary>
        public float Duration { get; }
        /// <summary>Shake intensity in pixels / 震动强度（像素位移）</summary>
        public float Intensity { get; }

        public ShakeCommand(float duration, float intensity)
        {
            Duration = duration;
            Intensity = intensity;
        }
    }
}
