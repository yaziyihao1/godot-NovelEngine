namespace NovelEngine.Commands
{
    /// <summary>
    /// Command: Hide a character sprite with optional fade-out.
    /// 隐藏角色立绘。
    /// Usage: @hide character_id [fade_time]
    /// </summary>
    public class HideCommand : ScriptCommand
    {
        public string CharacterId { get; }
        /// <summary>Fade-out time in seconds (0 = instant) / 淡出时间秒数（0=立即）</summary>
        public float FadeTime { get; }

        public HideCommand(string characterId, float fadeTime = 0f)
        {
            CharacterId = characterId;
            FadeTime = fadeTime;
        }
    }
}
