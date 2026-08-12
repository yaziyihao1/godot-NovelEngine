using Godot;

namespace NovelEngine
{
    /// <summary>
    /// Applies a screen shake effect to the active Camera2D.
    /// 对当前 Camera2D 施加屏幕震动效果。
    /// </summary>
    public partial class ShakeController : Node
    {
        private Camera2D shakeTarget;
        private Vector2 originalPosition;
        private Tween activeTween;
        private bool isShaking = false;

        public override void _Ready()
        {
            shakeTarget = GetViewport().GetCamera2D();

            if (shakeTarget != null)
            {
                originalPosition = shakeTarget.Position;
            }
            else
            {
                GD.PrintErr("[ShakeController] No Camera2D found in scene. Shake unavailable.");
            }
        }

        /// <summary>
        /// Shake the camera for a duration with given intensity.
        /// 以指定强度震动摄像机一段时间。
        /// </summary>
        /// <param name="duration">Duration in seconds / 持续时间（秒）</param>
        /// <param name="intensity">Intensity in pixels / 强度（像素）</param>
        public void Shake(float duration, float intensity)
        {
            if (isShaking || shakeTarget == null)
                return;

            isShaking = true;
            originalPosition = shakeTarget.Position;

            KillTween();
            activeTween = CreateTween();
            activeTween.SetLoops(Mathf.CeilToInt(duration / 0.05f));
            activeTween.TweenCallback(Callable.From(() =>
            {
                float x = (float)GD.RandRange(-intensity, intensity);
                float y = (float)GD.RandRange(-intensity, intensity);
                shakeTarget.Position = originalPosition + new Vector2(x, y);
            }));
            activeTween.TweenInterval(0.05f);
            activeTween.TweenCallback(Callable.From(() =>
            {
                shakeTarget.Position = originalPosition;
                isShaking = false;
            }));

            GD.Print($"[ShakeController] Shake: {duration}s, intensity={intensity}px");
        }

        private void KillTween()
        {
            if (activeTween != null && activeTween.IsValid())
                activeTween.Kill();
            activeTween = null;
        }
    }
}
