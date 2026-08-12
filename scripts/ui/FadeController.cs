using Godot;

namespace NovelEngine
{
    /// <summary>
    /// Controls screen fade-in/fade-out effects using a ColorRect.
    /// 使用 ColorRect 控制屏幕淡入/淡出效果。
    /// Requires a "FadeRect" ColorRect child (full-screen, initially transparent).
    /// </summary>
    public partial class FadeController : CanvasLayer
    {
        private ColorRect fadeRect;
        private Tween activeTween;

        public override void _Ready()
        {
            fadeRect = GetNode<ColorRect>("FadeRect");
            fadeRect.Color = new Color(0, 0, 0, 0);
            fadeRect.Visible = false;
        }

        /// <summary>
        /// Fade in: transition from transparent to the target color.
        /// 淡入：从透明过渡到目标颜色。
        /// </summary>
        public void FadeIn(float duration, Color targetColor)
        {
            KillTween();
            fadeRect.Visible = true;
            fadeRect.Color = new Color(targetColor.R, targetColor.G, targetColor.B, 0);

            activeTween = CreateTween();
            activeTween.TweenProperty(fadeRect, "color", targetColor, duration);
            activeTween.SetTrans(Tween.TransitionType.Linear);
            activeTween.SetEase(Tween.EaseType.InOut);

            GD.Print($"[FadeController] FadeIn: {duration}s -> {targetColor}");
        }

        /// <summary>
        /// Fade out: transition from current color to fully transparent.
        /// 淡出：从当前颜色过渡到完全透明。
        /// </summary>
        public void FadeOut(float duration)
        {
            KillTween();
            Color currentColor = fadeRect.Color;
            Color transparent = new Color(currentColor.R, currentColor.G, currentColor.B, 0);

            activeTween = CreateTween();
            activeTween.TweenProperty(fadeRect, "color", transparent, duration);
            activeTween.SetTrans(Tween.TransitionType.Linear);
            activeTween.SetEase(Tween.EaseType.InOut);
            activeTween.TweenCallback(Callable.From(() => fadeRect.Visible = false));

            GD.Print($"[FadeController] FadeOut: {duration}s");
        }

        private void KillTween()
        {
            if (activeTween != null && activeTween.IsValid())
            {
                activeTween.Kill();
            }
            activeTween = null;
        }
    }
}
