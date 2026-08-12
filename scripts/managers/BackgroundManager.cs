using Godot;

namespace NovelEngine.Managers
{
    /// <summary>
    /// Manages the background image display.
    /// 管理背景图片的显示。
    /// Requires a "Background" TextureRect child in the scene.
    /// </summary>
    public partial class BackgroundManager : Node
    {
        private TextureRect background;

        public override void _Ready()
        {
            background = GetNode<TextureRect>("Background");
        }

        /// <summary>
        /// Set the background image by name (without extension).
        /// 按名称设置背景图片（不含扩展名）。
        /// </summary>
        public void SetBackground(string backgroundName)
        {
            string path = $"{EngineConfig.BackgroundDirectory}{backgroundName}{EngineConfig.BackgroundExtension}";
            Texture2D texture = GD.Load<Texture2D>(path);

            if (texture == null)
            {
                GD.PrintErr($"[BackgroundManager] Background not found: {path}");
                return;
            }

            background.Texture = texture;
            GD.Print($"[BackgroundManager] Background changed: {backgroundName}");
        }
    }
}
