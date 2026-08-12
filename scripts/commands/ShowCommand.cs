namespace NovelEngine.Commands
{
    /// <summary>
    /// Command: Show a character sprite at a position with an expression.
    /// 在指定位置显示角色立绘和表情。
    /// Usage: @show character_id expression position [fade_time]
    /// </summary>
    public class ShowCommand : ScriptCommand
    {
        public string CharacterId { get; }
        public string Expression { get; }
        public string Position { get; }
        /// <summary>Fade-in time in seconds (0 = instant) / 淡入时间秒数（0=立即）</summary>
        public float FadeTime { get; }

        public ShowCommand(string characterId, string expression, string position, float fadeTime = 0f)
        {
            CharacterId = characterId;
            Expression = expression;
            Position = position;
            FadeTime = fadeTime;
        }
    }
}
