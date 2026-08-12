using System;
using Godot;

namespace NovelEngine
{
    /// <summary>
    /// A single choice button with normal/highlight states and click sound.
    /// 单个选项按钮：具有常亮/高亮状态和点击音效。
    /// Formerly named "长选择按钮" (LongChoiceButton) in the original project.
    /// </summary>
    public partial class ChoiceButton : Control
    {
        private Button hitArea;
        private ColorRect normalState;
        private ColorRect highlightState;
        private RichTextLabel textLabel;
        private AudioStreamPlayer soundEffect;

        /// <summary>Index of this choice in the choice list / 此选项在列表中的索引</summary>
        public int ChoiceIndex { get; set; }

        /// <summary>Fired when this button is clicked / 点击时触发</summary>
        public event Action<int> OnClicked;

        public override void _Ready()
        {
            hitArea = GetNode<Button>("HitArea");
            normalState = GetNode<ColorRect>("NormalState");
            highlightState = GetNode<ColorRect>("HighlightState");
            textLabel = GetNode<RichTextLabel>("TextLabel");
            soundEffect = GetNode<AudioStreamPlayer>("SoundEffect");

            normalState.Visible = true;
            highlightState.Visible = false;

            hitArea.MouseEntered += OnMouseEntered;
            hitArea.MouseExited += OnMouseExited;
            hitArea.Pressed += OnPressed;
        }

        /// <summary>Set the text displayed on this button / 设置按钮显示文字</summary>
        public void SetChoiceText(string text)
        {
            textLabel.Text = text;
        }

        private void OnMouseEntered()
        {
            normalState.Visible = false;
            highlightState.Visible = true;
        }

        private void OnMouseExited()
        {
            normalState.Visible = true;
            highlightState.Visible = false;
        }

        private void OnPressed()
        {
            soundEffect?.Play();
            GD.Print($"[ChoiceButton] Clicked: {ChoiceIndex}");
            OnClicked?.Invoke(ChoiceIndex);
        }
    }
}
