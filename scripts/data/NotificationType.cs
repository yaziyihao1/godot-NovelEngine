namespace NovelEngine.Data
{
    /// <summary>
    /// Types of notification popups displayed to the player.
    /// 通知弹窗的类型。
    /// </summary>
    public enum NotificationType
    {
        /// <summary>General purpose notification / 普通通知</summary>
        Normal,
        /// <summary>New clue or evidence discovered / 发现新线索或证物</summary>
        Evidence,
        /// <summary>Affection or suspicion change / 好感度或怀疑度变化</summary>
        Relationship,
        /// <summary>Warning or danger alert / 警告或危险提示</summary>
        Warning,
        /// <summary>System-level message / 系统消息</summary>
        System
    }
}
