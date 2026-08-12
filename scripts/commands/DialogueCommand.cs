namespace NovelEngine.Commands
{
    /// <summary>
    /// Command: Display a line of dialogue.
    /// 显示一句对话。
    /// Usage: characterID: text
    /// </summary>
    public class DialogueCommand : ScriptCommand
    {
        /// <summary>Character ID shown in the dialogue box / 对话框中显示的角色ID</summary>
        public string CharacterID { get; }
        /// <summary>Dialogue text content / 对话文本内容</summary>
        public string Text { get; }

        public DialogueCommand(string characterID, string text)
        {
            CharacterID = characterID;
            Text = text;
        }
    }
}
