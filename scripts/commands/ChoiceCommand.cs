using NovelEngine.Data;

namespace NovelEngine.Commands
{
    /// <summary>
    /// Command: Present a choice to the player.
    /// 向玩家展示选项。
    /// Usage: @choice ... @endchoice block with id|text format
    /// </summary>
    public class ChoiceCommand : ScriptCommand
    {
        /// <summary>Array of choice options / 选项数组</summary>
        public ChoiceOption[] Options { get; }

        public ChoiceCommand(ChoiceOption[] options)
        {
            Options = options;
        }
    }
}
