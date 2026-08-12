namespace NovelEngine.Commands
{
    /// <summary>
    /// Command: Screen fade effect.
    /// 屏幕淡入淡出效果。
    /// Usage: @fadein duration [color] | @fadeout duration
    /// </summary>
    public class FadeCommand : ScriptCommand
    {
        /// <summary>"in" or "out" / 淡入或淡出</summary>
        public string Direction { get; }
        /// <summary>Duration in seconds / 持续时间（秒）</summary>
        public float Duration { get; }
        /// <summary>Target color for fade-in (only used when Direction="in") / 淡入目标颜色</summary>
        private string ColorName { get; }

        public FadeCommand(string direction, float duration, string colorName = "black")
        {
            Direction = direction;
            Duration = duration;
            ColorName = colorName;
        }

        /// <summary>
        /// Convert color name string to Godot Color.
        /// 将颜色名称字符串转换为 Godot Color。
        /// Supported: black, white, red. Hex codes like "#ff0000" also work.
        /// </summary>
        public Godot.Color GetColor()
        {
            return ColorName.ToLower() switch
            {
                "black" => Godot.Colors.Black,
                "white" => Godot.Colors.White,
                "red" => Godot.Colors.Red,
                _ => ParseHexColor(ColorName)
            };
        }

        private static Godot.Color ParseHexColor(string hex)
        {
            if (hex.StartsWith("#") && hex.Length >= 7)
            {
                float r = int.Parse(hex.Substring(1, 2), System.Globalization.NumberStyles.HexNumber) / 255f;
                float g = int.Parse(hex.Substring(3, 2), System.Globalization.NumberStyles.HexNumber) / 255f;
                float b = int.Parse(hex.Substring(5, 2), System.Globalization.NumberStyles.HexNumber) / 255f;
                return new Godot.Color(r, g, b, 1);
            }
            return Godot.Colors.Black;
        }
    }
}
