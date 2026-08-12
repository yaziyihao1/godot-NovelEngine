using System.Collections.Generic;
using System.Text.Json;
using Godot;
using NovelEngine.Data;

namespace NovelEngine.Managers
{
    /// <summary>
    /// Singleton database mapping character expressions to sprite file paths.
    /// 角色表情与立绘文件路径映射的单例数据库。
    /// Loads portrait data from resources/portraits/portraits.json.
    /// 从 resources/portraits/portraits.json 加载立绘数据。
    ///
    /// JSON format:
    /// {
    ///   "portraits": [
    ///     { "characterId": "hero", "expression": "normal", "path": "res://resources/sprites/hero/hero_normal.png" },
    ///     ...
    ///   ]
    /// }
    /// </summary>
    public class PortraitDatabase
    {
        public static PortraitDatabase Instance { get; } = new PortraitDatabase();

        /// <summary>characterId -> (expression -> path) / 角色ID -> (表情 -> 路径)</summary>
        private Dictionary<string, Dictionary<string, string>> portraitPaths = new();

        private PortraitDatabase() { }

        /// <summary>
        /// Load portrait mappings from a JSON file.
        /// 从JSON文件加载立绘映射。
        /// </summary>
        public void LoadFromJson(string jsonPath)
        {
            if (!FileAccess.FileExists(jsonPath))
            {
                GD.PrintErr($"[PortraitDatabase] JSON file not found: {jsonPath}");
                return;
            }

            using var file = FileAccess.Open(jsonPath, FileAccess.ModeFlags.Read);
            string jsonText = file.GetAsText();

            try
            {
                var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
                var data = JsonSerializer.Deserialize<PortraitDatabaseData>(jsonText, options);

                if (data?.Portraits != null)
                {
                    portraitPaths.Clear();
                    foreach (var p in data.Portraits)
                    {
                        if (!portraitPaths.ContainsKey(p.CharacterId))
                            portraitPaths[p.CharacterId] = new Dictionary<string, string>();
                        portraitPaths[p.CharacterId][p.Expression] = p.Path;
                    }
                }
                GD.Print($"[PortraitDatabase] Loaded portraits for {portraitPaths.Count} characters");
            }
            catch (System.Exception e)
            {
                GD.PrintErr($"[PortraitDatabase] JSON parse error: {e.Message}");
            }
        }

        /// <summary>
        /// Get portrait path for a character and expression.
        /// 获取指定角色和表情的立绘路径。
        /// </summary>
        public string GetPath(string characterId, string expression)
        {
            if (portraitPaths.TryGetValue(characterId, out var exprs) &&
                exprs.TryGetValue(expression, out string path))
                return path;

            GD.PrintErr($"[PortraitDatabase] Portrait path not found: {characterId}/{expression}");
            return "";
        }

        /// <summary>
        /// Get all available expressions for a character.
        /// 获取角色的所有可用表情。
        /// </summary>
        public string[] GetExpressions(string characterId)
        {
            if (portraitPaths.TryGetValue(characterId, out var exprs))
            {
                string[] arr = new string[exprs.Count];
                exprs.Keys.CopyTo(arr, 0);
                return arr;
            }
            return System.Array.Empty<string>();
        }

        /// <summary>
        /// Check if a character has portrait data registered.
        /// 检查角色是否注册了立绘数据。
        /// </summary>
        public bool HasCharacter(string characterId)
        {
            return portraitPaths.ContainsKey(characterId);
        }

        /// <summary>
        /// JSON root wrapper for deserialization.
        /// JSON根对象包装。
        /// </summary>
        private class PortraitDatabaseData
        {
            public List<PortraitData> Portraits { get; set; } = new();
        }
    }
}
