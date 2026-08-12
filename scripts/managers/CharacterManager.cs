using System.Collections.Generic;
using Godot;

namespace NovelEngine.Managers
{
    /// <summary>
    /// Manages all character sprite slots (left, center, right) and texture caching.
    /// 管理所有角色立绘槽位和贴图缓存。
    /// Automatically discovers child CharacterSlot nodes.
    /// 自动发现子节点中的 CharacterSlot。
    /// </summary>
    public partial class CharacterManager : Node
    {
        /// <summary>Texture cache: path -> Texture / 贴图缓存</summary>
        private Dictionary<string, Texture2D> textureCache = new();

        /// <summary>Position -> CharacterSlot (e.g. "left", "center", "right") / 位置 -> 角色槽位</summary>
        private Dictionary<string, CharacterSlot> slots = new();

        /// <summary>Character ID -> position it currently occupies / 角色ID -> 当前占据的位置</summary>
        private Dictionary<string, string> characterPosition = new();

        public override void _Ready()
        {
            FindSlots();
        }

        /// <summary>
        /// Scan child nodes and register all CharacterSlot instances.
        /// 扫描子节点，注册所有 CharacterSlot 实例。
        /// Child node name (lowercase) is used as the position identifier.
        /// "slot" suffix is automatically removed.
        /// </summary>
        private void FindSlots()
        {
            foreach (Node child in GetChildren())
            {
                if (child is CharacterSlot slot)
                {
                    string position = child.Name.ToString().ToLower();
                    // Remove "slot" suffix / 移除 "slot" 后缀
                    if (position.EndsWith("slot"))
                        position = position.Substring(0, position.Length - 4);

                    slots[position] = slot;
                    GD.Print($"[CharacterManager] Registered slot: {position} -> {child.Name}");
                }
            }

            if (slots.Count == 0)
            {
                GD.Print("[CharacterManager] No CharacterSlot children found");
            }
        }

        /// <summary>Manually register a slot / 手动注册槽位</summary>
        public void RegisterSlot(string position, CharacterSlot slot)
        {
            slots[position.ToLower()] = slot;
        }

        /// <summary>
        /// Show a character sprite at a position with an expression.
        /// 在指定位置显示角色的指定表情立绘。
        /// </summary>
        public void ShowCharacter(string characterId, string expression, string position, float fadeTime = 0f)
        {
            if (!PortraitDatabase.Instance.HasCharacter(characterId))
            {
                GD.PrintErr($"[CharacterManager] Unknown character: {characterId}");
                return;
            }

            string path = PortraitDatabase.Instance.GetPath(characterId, expression);
            if (string.IsNullOrEmpty(path))
                return;

            Texture2D texture = GetOrLoadTexture(path);
            if (texture == null)
                return;

            position = position.ToLower();
            if (!slots.TryGetValue(position, out CharacterSlot slot))
            {
                GD.PrintErr($"[CharacterManager] Position not found: {position}");
                return;
            }

            // If character is already shown at another position, hide first
            if (characterPosition.TryGetValue(characterId, out string oldPos) && oldPos != position)
            {
                if (slots.TryGetValue(oldPos, out CharacterSlot oldSlot))
                    oldSlot.Clear();
                characterPosition.Remove(characterId);
            }

            // If this position has another character, clear it
            foreach (var kv in characterPosition)
            {
                if (kv.Value == position && kv.Key != characterId)
                {
                    characterPosition.Remove(kv.Key);
                    break;
                }
            }

            slot.Show(texture, characterId, expression, fadeTime);
            characterPosition[characterId] = position;
            GD.Print($"[CharacterManager] Show: {characterId}/{expression} -> {position}");
        }

        /// <summary>
        /// Change expression of an already-visible character.
        /// 切换已显示角色的表情。
        /// </summary>
        public void ChangeExpression(string characterId, string expression)
        {
            if (!characterPosition.TryGetValue(characterId, out string position))
            {
                GD.PrintErr($"[CharacterManager] Character not shown, cannot change expression: {characterId}");
                return;
            }

            string path = PortraitDatabase.Instance.GetPath(characterId, expression);
            if (string.IsNullOrEmpty(path))
                return;

            Texture2D texture = GetOrLoadTexture(path);
            if (texture == null)
                return;

            if (slots.TryGetValue(position, out CharacterSlot slot))
            {
                slot.ChangeExpression(texture, expression);
                GD.Print($"[CharacterManager] Expression changed: {characterId} -> {expression}");
            }
        }

        /// <summary>Hide a specific character / 隐藏指定角色</summary>
        public void HideCharacter(string characterId, float fadeTime = 0f)
        {
            if (!characterPosition.TryGetValue(characterId, out string position))
                return;

            if (slots.TryGetValue(position, out CharacterSlot slot))
                slot.HideSlot(fadeTime);

            characterPosition.Remove(characterId);
            GD.Print($"[CharacterManager] Hide: {characterId}");
        }

        /// <summary>Clear all characters at a position / 清空指定位置</summary>
        public void ClearPosition(string position)
        {
            position = position.ToLower();

            string toRemove = "";
            foreach (var kv in characterPosition)
            {
                if (kv.Value == position)
                {
                    toRemove = kv.Key;
                    break;
                }
            }
            if (!string.IsNullOrEmpty(toRemove))
                characterPosition.Remove(toRemove);

            if (slots.TryGetValue(position, out CharacterSlot slot))
            {
                slot.Clear();
                GD.Print($"[CharacterManager] Position cleared: {position}");
            }
        }

        /// <summary>Hide all characters / 隐藏所有角色</summary>
        public void HideAll()
        {
            foreach (var slot in slots.Values)
                slot.Clear();
            characterPosition.Clear();
            GD.Print("[CharacterManager] Hide all");
        }

        /// <summary>Load texture with caching / 带缓存的贴图加载</summary>
        private Texture2D GetOrLoadTexture(string path)
        {
            if (textureCache.TryGetValue(path, out Texture2D cached))
                return cached;

            if (!FileAccess.FileExists(path))
            {
                GD.PrintErr($"[CharacterManager] Sprite file not found: {path}");
                return null;
            }

            Texture2D texture = GD.Load<Texture2D>(path);
            if (texture != null)
                textureCache[path] = texture;

            return texture;
        }
    }
}
