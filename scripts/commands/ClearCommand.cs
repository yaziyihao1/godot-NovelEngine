namespace NovelEngine.Commands
{
    /// <summary>
    /// Command: Clear all characters from a position slot.
    /// 清空指定位置上的所有角色。
    /// Usage: @clear position
    /// </summary>
    public class ClearCommand : ScriptCommand
    {
        /// <summary>Position to clear (left, center, right) / 要清空的位置</summary>
        public string Position { get; }

        public ClearCommand(string position)
        {
            Position = position;
        }
    }
}
