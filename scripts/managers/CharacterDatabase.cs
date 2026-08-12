using System.Collections.Generic;
using System.Text.Json;
using Godot;
using NovelEngine.Data;

namespace NovelEngine.Managers
{
    /// <summary>
    /// Singleton database for character metadata (name + portrait icon).
    /// 角色元数据单例数据库（姓名+头像图标）。
    /// Loads character data from resources/characters/characters.json.
    /// 从 resources/characters/characters.json 加载角色数据。
    ///
    /// JSON format:
    /// {
    ///   "characters": [
    ///     { "id": "hero", "name": "Hero", "portraitPath": "res://resources/..." },
    ///     ...
    ///   ]
    /// }
    /// </summary>
    public class CharacterDatabase
    {
        public static CharacterDatabase Instance { get; } = new CharacterDatabase();

        private Dictionary<string, CharacterData> characters = new();
        private Dictionary<string, Texture2D> portraitCache = new();

        private CharacterDatabase() { }

        /// <summary>
        /// Load characters from a JSON file.
        /// 从JSON文件加载角色数据。
        /// </summary>
        public void LoadFromJson(string jsonPath)
        {
            if (!FileAccess.FileExists(jsonPath))
            {
                GD.PrintErr($"[CharacterDatabase] JSON file not found: {jsonPath}");
                return;
            }

            using var file = FileAccess.Open(jsonPath, FileAccess.ModeFlags.Read);
            string jsonText = file.GetAsText();

            try
            {
                var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
                var data = JsonSerializer.Deserialize<CharacterDatabaseData>(jsonText, options);

                if (data?.Characters != null)
                {
                    characters.Clear();
                    foreach (var ch in data.Characters)
                    {
                        characters[ch.Id] = ch;
                        GD.Print($"[CharacterDatabase] Registered: {ch.Id} -> {ch.Name}");
                    }
                }
                GD.Print($"[CharacterDatabase] Loaded {characters.Count} characters from JSON");
            }
            catch (System.Exception e)
            {
                GD.PrintErr($"[CharacterDatabase] JSON parse error: {e.Message}");
            }
        }

        /// <summary>
        /// Get display name for a character ID.
        /// 获取角色ID对应的显示名称。
        /// </summary>
        public string GetName(string id)
        {
            if (characters.TryGetValue(id, out var ch))
                return ch.Name;
            return "";
        }

        /// <summary>
        /// Get portrait texture for a character ID (with caching).
        /// 获取角色头像纹理（带缓存）。
        /// </summary>
        public Texture2D GetPortrait(string id)
        {
            if (portraitCache.TryGetValue(id, out Texture2D cached))
                return cached;

            if (!characters.TryGetValue(id, out var ch) || string.IsNullOrEmpty(ch.PortraitPath))
                return null;

            var texture = GD.Load<Texture2D>(ch.PortraitPath);
            if (texture != null)
                portraitCache[id] = texture;

            return texture;
        }

        /// <summary>
        /// Check if a character ID exists in the database.
        /// 检查角色ID是否存在于数据库中。
        /// </summary>
        public bool HasCharacter(string id)
        {
            return characters.ContainsKey(id);
        }

        /// <summary>
        /// JSON root wrapper for deserialization.
        /// JSON根对象包装，用于反序列化。
        /// </summary>
        private class CharacterDatabaseData
        {
            public List<CharacterData> Characters { get; set; } = new();
        }
    }
}
