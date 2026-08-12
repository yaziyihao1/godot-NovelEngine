using Godot;

namespace NovelEngine.Managers
{
    /// <summary>
    /// A single character portrait slot that manages one TextureRect.
    /// 单个角色立绘槽位，管理一个 TextureRect。
    /// Supports show (with fade-in), expression change, hide (with fade-out), and clear.
    /// </summary>
    public partial class CharacterSlot : Control
    {
        private TextureRect textureRect;
        private Tween activeTween;

        /// <summary>Currently displayed character ID (empty = none) / 当前显示的角色ID</summary>
        public string CurrentCharacterId { get; private set; } = "";

        /// <summary>Current expression / 当前表情</summary>
        public string CurrentExpression { get; private set; } = "";

        /// <summary>Current texture / 当前贴图</summary>
        public Texture2D CurrentTexture { get; private set; }

        public override void _Ready()
        {
            textureRect = GetNodeOrNull<TextureRect>("TextureRect");
            if (textureRect == null && GetChildCount() > 0 && GetChild(0) is TextureRect tr)
                textureRect = tr;

            // Start hidden / 初始隐藏
            if (textureRect != null)
            {
                textureRect.Modulate = new Color(1, 1, 1, 0);
                textureRect.Visible = false;
            }
            Visible = false;
        }

        /// <summary>
        /// Show a character sprite with optional fade-in.
        /// 显示角色立绘，可选淡入效果。
        /// </summary>
        public void Show(Texture2D texture, string characterId, string expression, float fadeTime = 0f)
        {
            if (textureRect == null)
            {
                GD.PrintErr("[CharacterSlot] TextureRect not found");
                return;
            }

            CurrentCharacterId = characterId;
            CurrentExpression = expression;
            CurrentTexture = texture;

            textureRect.Texture = texture;
            textureRect.Visible = true;

            KillTween();

            if (fadeTime > 0)
            {
                // Fade in / 淡入
                textureRect.Modulate = new Color(1, 1, 1, 0);
                activeTween = CreateTween();
                activeTween.TweenProperty(textureRect, "modulate", new Color(1, 1, 1, 1), fadeTime);
                activeTween.SetTrans(Tween.TransitionType.Linear);
                activeTween.SetEase(Tween.EaseType.InOut);
            }
            else
            {
                textureRect.Modulate = new Color(1, 1, 1, 1);
            }

            Visible = true;
        }

        /// <summary>
        /// Change expression only (immediate, no fade).
        /// 仅切换表情（立即，无动画）。
        /// </summary>
        public void ChangeExpression(Texture2D texture, string expression)
        {
            if (textureRect == null || string.IsNullOrEmpty(CurrentCharacterId))
                return;

            CurrentExpression = expression;
            CurrentTexture = texture;
            textureRect.Texture = texture;

            textureRect.Modulate = new Color(1, 1, 1, 1);
            textureRect.Visible = true;
            Visible = true;
        }

        /// <summary>
        /// Hide the slot with optional fade-out.
        /// 隐藏槽位，可选淡出效果。
        /// </summary>
        public void HideSlot(float fadeTime = 0f)
        {
            if (textureRect == null)
                return;

            KillTween();

            if (fadeTime > 0)
            {
                activeTween = CreateTween();
                activeTween.TweenProperty(textureRect, "modulate", new Color(1, 1, 1, 0), fadeTime);
                activeTween.SetTrans(Tween.TransitionType.Linear);
                activeTween.SetEase(Tween.EaseType.InOut);
                activeTween.TweenCallback(Callable.From(() =>
                {
                    textureRect.Visible = false;
                    Visible = false;
                }));
            }
            else
            {
                textureRect.Modulate = new Color(1, 1, 1, 0);
                textureRect.Visible = false;
                Visible = false;
            }

            CurrentCharacterId = "";
            CurrentExpression = "";
            CurrentTexture = null;
        }

        /// <summary>
        /// Clear the slot immediately (no animation).
        /// 立即清空槽位（无动画）。
        /// </summary>
        public void Clear()
        {
            KillTween();

            if (textureRect != null)
            {
                textureRect.Texture = null;
                textureRect.Visible = false;
                textureRect.Modulate = new Color(1, 1, 1, 0);
            }

            Visible = false;
            CurrentCharacterId = "";
            CurrentExpression = "";
            CurrentTexture = null;
        }

        private void KillTween()
        {
            if (activeTween != null && activeTween.IsValid())
                activeTween.Kill();
            activeTween = null;
        }
    }
}
