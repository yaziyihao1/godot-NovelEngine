using System;
using Godot;
using NovelEngine.Data;

namespace NovelEngine
{
    /// <summary>
    /// Manages the choice selection UI - instantiates ChoiceButton prefabs.
    /// 管理选项选择UI - 实例化 ChoiceButton 预制体。
    /// </summary>
    public partial class ChoiceUI : Control
    {
        private VBoxContainer container;
        private PackedScene choiceScene;

        /// <summary>Fired when the player selects a choice / 玩家选择时触发</summary>
        public event Action<int> ChoiceSelected;

        public override void _Ready()
        {
            container = GetNode<VBoxContainer>("VBoxContainer");
            choiceScene = GD.Load<PackedScene>(EngineConfig.ChoiceButtonScene);
        }

        /// <summary>
        /// Display choice options to the player.
        /// 向玩家展示选项。
        /// </summary>
        public void ShowChoices(ChoiceOption[] options)
        {
            GD.Print("[ChoiceUI] Showing choices");
            ClearChoices();

            for (int i = 0; i < options.Length; i++)
            {
                ChoiceButton button = choiceScene.Instantiate<ChoiceButton>();
                button.ChoiceIndex = i;
                button.OnClicked += OnButtonClicked;
                container.AddChild(button);
                button.SetChoiceText(options[i].Text);
                GD.Print($"[ChoiceUI] Created button: {options[i].Text}");
            }
        }

        /// <summary>Remove all choice buttons / 移除所有选项按钮</summary>
        public void ClearChoices()
        {
            foreach (Node child in container.GetChildren())
            {
                child.QueueFree();
            }
        }

        private void OnButtonClicked(int index)
        {
            ClearChoices();
            ChoiceSelected?.Invoke(index);
        }
    }
}
