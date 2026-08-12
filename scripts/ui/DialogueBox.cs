using Godot;
using NovelEngine.Managers;

namespace NovelEngine
{
    /// <summary>
    /// Dialogue box UI with character portrait, name label, and typewriter text effect.
    /// 对话框UI：包含角色头像、姓名标签和逐字打字效果。
    /// </summary>
    public partial class DialogueBox : CanvasLayer
    {
        // ==================== UI nodes / UI节点 ====================
        private TextureRect portrait;
        private RichTextLabel nameLabel;
        private RichTextLabel textLabel;

        // ==================== Character database / 角色数据库 ====================
        private CharacterDatabase db = CharacterDatabase.Instance;

        // ==================== Typewriter / 打字效果 ====================
        private float textSpeed = 0.05f;
        private bool isTyping = false;
        public bool IsTyping => isTyping;
        private string fullText = "";
        private int currentIndex = 0;

        public override void _Ready()
        {
            portrait = GetNode<TextureRect>("DialoguePanel/MarginContainer/HBoxContainer/Portrait");
            nameLabel = GetNode<RichTextLabel>("DialoguePanel/MarginContainer/HBoxContainer/TextBox/NameLabel");
            textLabel = GetNode<RichTextLabel>("DialoguePanel/MarginContainer/HBoxContainer/TextBox/Text");
        }

        /// <summary>
        /// Show a dialogue line with typewriter effect.
        /// 以打字效果显示一句对话。
        /// </summary>
        /// <param name="characterID">Character ID for portrait and name lookup / 角色ID</param>
        /// <param name="text">Dialogue text / 对话文本</param>
        public async void ShowDialogue(string characterID, string text)
        {
            // Set portrait / 设置头像
            Texture2D tex = db.GetPortrait(characterID);
            if (tex == null)
            {
                portrait.Visible = false;
            }
            else
            {
                portrait.Visible = true;
                portrait.Texture = tex;
            }

            // Set name / 设置姓名
            string name = db.GetName(characterID);
            if (string.IsNullOrEmpty(name))
            {
                nameLabel.Visible = false;
            }
            else
            {
                nameLabel.Visible = true;
                nameLabel.Text = name;
            }

            // Start typewriter / 启动打字机
            fullText = text;
            currentIndex = 0;
            textLabel.Text = "";
            isTyping = true;

            while (currentIndex < fullText.Length)
            {
                if (!isTyping)
                    break;

                textLabel.Text += fullText[currentIndex];
                currentIndex++;

                await ToSignal(
                    GetTree().CreateTimer(textSpeed),
                    SceneTreeTimer.SignalName.Timeout
                );
            }

            isTyping = false;
        }

        /// <summary>
        /// Immediately show the full text, skipping the typewriter animation.
        /// 立即显示全文，跳过打字动画。
        /// </summary>
        public void FinishTyping()
        {
            if (!isTyping)
                return;

            isTyping = false;
            currentIndex = fullText.Length;
            textLabel.Text = fullText;
        }
    }
}
