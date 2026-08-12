namespace NovelEngine.Commands
{
    /// <summary>
    /// Command: Change the expression of an already-visible character.
    /// 切换已显示角色的表情。
    /// Usage: @expression character_id expression
    /// </summary>
    public class ExpressionCommand : ScriptCommand
    {
        public string CharacterId { get; }
        public string Expression { get; }

        public ExpressionCommand(string characterId, string expression)
        {
            CharacterId = characterId;
            Expression = expression;
        }
    }
}
