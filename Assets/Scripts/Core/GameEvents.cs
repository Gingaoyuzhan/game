using System;

namespace CareerLife.Core
{
    /// <summary>
    /// 游戏事件系统 - 使用 C# 事件实现松耦合
    /// </summary>
    public static class GameEvents
    {
        // 游戏流程事件
        public static Action OnGamePaused;
        public static Action OnGameResumed;
        public static Action OnGameSaved;
        public static Action OnGameLoaded;

        // 时间系统事件
        public static Action<int> OnDayChanged;          // 参数: 新的天数
        public static Action<int, int> OnTimeChanged;    // 参数: 小时, 分钟
        public static Action OnDayStart;
        public static Action OnDayEnd;

        // 金钱系统事件
        public static Action<float, string> OnMoneyChanged;  // 参数: 变化量, 原因
        public static Action<float> OnTotalAssetsChanged;    // 参数: 总资产

        // 股票系统事件
        public static Action OnMarketUpdate;
        public static Action<string, int, float> OnStockBought;  // 参数: 股票代码, 数量, 价格
        public static Action<string, int, float> OnStockSold;    // 参数: 股票代码, 数量, 价格

        // 求职系统事件
        public static Action<string> OnJobApplied;           // 参数: 职位ID
        public static Action<string> OnApplicationViewed;    // 参数: 申请ID
        public static Action<string> OnInterviewInvited;     // 参数: 申请ID
        public static Action<string> OnInterviewCompleted;   // 参数: 申请ID
        public static Action<string> OnOfferReceived;        // 参数: 申请ID
        public static Action<string> OnOfferAccepted;        // 参数: 申请ID
        public static Action<string> OnApplicationRejected;  // 参数: 申请ID
        public static Action OnJobsUpdated;

        // 职场系统事件
        public static Action<string, int> OnRelationshipChanged;  // 参数: NPC名称, 变化量
        public static Action<string> OnTaskCompleted;             // 参数: 任务ID
        public static Action<int> OnMoodChanged;                  // 参数: 新心情值
        public static Action<int> OnStressChanged;                // 参数: 新压力值

        // UI 事件
        public static Action<string, string, float> OnNotification;  // 参数: 类型, 消息, 持续时间

        /// <summary>
        /// 清理所有事件订阅（场景切换时调用）
        /// </summary>
        public static void ClearAll()
        {
            OnGamePaused = null;
            OnGameResumed = null;
            OnGameSaved = null;
            OnGameLoaded = null;
            OnDayChanged = null;
            OnTimeChanged = null;
            OnDayStart = null;
            OnDayEnd = null;
            OnMoneyChanged = null;
            OnTotalAssetsChanged = null;
            OnMarketUpdate = null;
            OnStockBought = null;
            OnStockSold = null;
            OnJobApplied = null;
            OnApplicationViewed = null;
            OnInterviewInvited = null;
            OnInterviewCompleted = null;
            OnOfferReceived = null;
            OnOfferAccepted = null;
            OnApplicationRejected = null;
            OnJobsUpdated = null;
            OnRelationshipChanged = null;
            OnTaskCompleted = null;
            OnMoodChanged = null;
            OnStressChanged = null;
            OnNotification = null;
        }
    }
}
