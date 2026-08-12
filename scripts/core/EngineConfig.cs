namespace NovelEngine
{
    /// <summary>
    /// Centralized engine configuration and resource paths.
    /// 引擎核心配置和资源路径管理。
    /// All paths are static fields that can be modified at runtime before loading scripts.
    /// 所有路径均为静态字段，可在加载脚本前在运行时修改。
    /// </summary>
    public static class EngineConfig
    {
        // ========================
        // Scripts / 剧本
        // ========================

        /// <summary>Directory where script files (.txt) are stored / 剧本文件存储目录</summary>
        public static string ScriptDirectory = "res://demo/";

        // ========================
        // Backgrounds / 背景
        // ========================

        /// <summary>Directory where background images are stored / 背景图片存储目录</summary>
        public static string BackgroundDirectory = "res://resources/backgrounds/";

        // ========================
        // BGM / 背景音乐
        // ========================

        /// <summary>Directory where BGM audio files are stored / 背景音乐文件存储目录</summary>
        public static string BgmDirectory = "res://resources/bgm/";

        // ========================
        // CV / 语音
        // ========================

        /// <summary>Directory where character voice files are stored / 角色语音文件存储目录</summary>
        public static string CvDirectory = "res://resources/cv/";

        // ========================
        // Sprites / 立绘
        // ========================

        /// <summary>Directory where character standing sprites are stored / 角色立绘存储目录</summary>
        public static string SpriteDirectory = "res://resources/sprites/";

        // ========================
        // Character Database / 角色数据库
        // ========================

        /// <summary>Path to character configuration JSON / 角色配置JSON文件路径</summary>
        public static string CharacterDatabasePath = "res://resources/characters/characters.json";

        // ========================
        // Portrait Database / 立绘数据库
        // ========================

        /// <summary>Path to portrait configuration JSON / 立绘配置JSON文件路径</summary>
        public static string PortraitDatabasePath = "res://resources/portraits/portraits.json";

        // ========================
        // Videos / 视频
        // ========================

        /// <summary>Directory where video files are stored / 视频文件存储目录</summary>
        public static string VideoDirectory = "res://resources/videos/";

        // ========================
        // Scene References / 场景引用
        // ========================

        /// <summary>Path to the ChoiceButton PackedScene (.tscn) / 选择按钮预制场景路径</summary>
        public static string ChoiceButtonScene = "res://scenes/ChoiceButton.tscn";

        /// <summary>Path to the NotificationItem PackedScene (.tscn) / 通知项预制场景路径</summary>
        public static string NotificationItemScene = "res://scenes/NotificationItem.tscn";

        // ========================
        // Audio File Extensions / 音频文件扩展名
        // ========================

        /// <summary>Default BGM file extension / 默认BGM文件扩展名</summary>
        public static string BgmExtension = ".wav";

        /// <summary>Default CV file extension / 默认CV文件扩展名</summary>
        public static string CvExtension = ".wav";

        /// <summary>Default background image extension / 默认背景图片扩展名</summary>
        public static string BackgroundExtension = ".png";

        /// <summary>Default video file extension / 默认视频文件扩展名</summary>
        public static string VideoExtension = ".ogv";
    }
}
