using UnityEngine;
using UnityEngine.UI;
using TMPro;
using CareerLife.Core;
using CareerLife.Data;

namespace CareerLife.UI.Panels
{
    /// <summary>
    /// 游戏结束面板 - 对应 TypeScript 的 GameOverScene.ts
    /// </summary>
    public class GameOverPanel : MonoBehaviour
    {
        [Header("标题")]
        [SerializeField] private TextMeshProUGUI titleText;
        [SerializeField] private TextMeshProUGUI subtitleText;

        [Header("统计")]
        [SerializeField] private TextMeshProUGUI daysPlayedText;
        [SerializeField] private TextMeshProUGUI totalEarningsText;
        [SerializeField] private TextMeshProUGUI jobsHeldText;
        [SerializeField] private TextMeshProUGUI stockProfitText;

        [Header("评价")]
        [SerializeField] private TextMeshProUGUI rankText;
        [SerializeField] private TextMeshProUGUI commentText;

        [Header("按钮")]
        [SerializeField] private Button restartButton;
        [SerializeField] private Button mainMenuButton;

        private void Start()
        {
            InitializeUI();
            DisplayGameOverInfo();
        }

        private void InitializeUI()
        {
            if (restartButton != null) restartButton.onClick.AddListener(OnRestart);
            if (mainMenuButton != null) mainMenuButton.onClick.AddListener(OnMainMenu);
        }

        private void DisplayGameOverInfo()
        {
            var gameState = GameState.Instance;
            if (gameState == null)
            {
                ShowDefaultInfo();
                return;
            }

            var player = gameState.GetPlayer();
            var account = gameState.GetAccount();
            var time = gameState.GetTime();

            // 判断游戏结束原因
            GameOverReason reason = DetermineGameOverReason(player, account);
            SetTitle(reason);

            // 统计数据
            int daysPlayed = time?.Day ?? 1;
            float totalEarnings = player?.TotalEarnings ?? 0;
            int jobsHeld = player?.JobHistory?.Count ?? 0;
            float stockProfit = CalculateStockProfit();

            if (daysPlayedText != null) daysPlayedText.text = $"游戏天数: {daysPlayed} 天";
            if (totalEarningsText != null) totalEarningsText.text = $"总收入: ¥{totalEarnings:N0}";
            if (jobsHeldText != null) jobsHeldText.text = $"工作经历: {jobsHeld} 份";
            if (stockProfitText != null)
            {
                string sign = stockProfit >= 0 ? "+" : "";
                stockProfitText.text = $"股市盈亏: {sign}¥{stockProfit:N0}";
                stockProfitText.color = stockProfit >= 0 ? UIConfig.Colors.Success : UIConfig.Colors.Danger;
            }

            // 计算评价
            CalculateRank(daysPlayed, totalEarnings, stockProfit, reason);
        }

        private enum GameOverReason
        {
            Retired,        // 退休
            Fired,          // 被开除
            Bankrupt,       // 破产
            Burnout,        // 精神崩溃
            Voluntary       // 主动退出
        }

        private GameOverReason DetermineGameOverReason(PlayerInfo player, Account account)
        {
            if (player == null || account == null) return GameOverReason.Voluntary;

            // 检查各种结束条件
            if (player.Day >= 365) return GameOverReason.Retired;
            if (account.Cash < -10000) return GameOverReason.Bankrupt;
            if (player.Stress >= 100) return GameOverReason.Burnout;

            // 默认是主动退出
            return GameOverReason.Voluntary;
        }

        private void SetTitle(GameOverReason reason)
        {
            string title = "";
            string subtitle = "";
            Color titleColor = Color.white;

            switch (reason)
            {
                case GameOverReason.Retired:
                    title = "恭喜退休！";
                    subtitle = "你完成了一年的职场生涯";
                    titleColor = UIConfig.Colors.Success;
                    break;
                case GameOverReason.Fired:
                    title = "被开除了...";
                    subtitle = "你的职场之路戛然而止";
                    titleColor = UIConfig.Colors.Danger;
                    break;
                case GameOverReason.Bankrupt:
                    title = "破产了...";
                    subtitle = "财务状况陷入困境";
                    titleColor = UIConfig.Colors.Danger;
                    break;
                case GameOverReason.Burnout:
                    title = "精神崩溃...";
                    subtitle = "压力过大，需要休息";
                    titleColor = UIConfig.Colors.Warning;
                    break;
                case GameOverReason.Voluntary:
                    title = "游戏结束";
                    subtitle = "你选择了离开职场";
                    titleColor = UIConfig.Colors.Primary;
                    break;
            }

            if (titleText != null)
            {
                titleText.text = title;
                titleText.color = titleColor;
            }
            if (subtitleText != null) subtitleText.text = subtitle;
        }

        private float CalculateStockProfit()
        {
            var gameState = GameState.Instance;
            if (gameState == null) return 0;

            var positions = gameState.GetPositions();
            var market = Services.StockMarket.Instance;
            if (positions == null || market == null) return 0;

            float totalProfit = 0;
            foreach (var pos in positions)
            {
                var stock = market.GetStock(pos.Code);
                if (stock != null)
                {
                    totalProfit += (stock.CurrentPrice - pos.CostPrice) * pos.Quantity;
                }
            }

            return totalProfit;
        }

        private void CalculateRank(int days, float earnings, float stockProfit, GameOverReason reason)
        {
            // 计算综合得分
            float score = 0;

            // 天数得分 (最多365天 = 100分)
            score += Mathf.Min(days / 365f * 100f, 100f);

            // 收入得分 (10万 = 100分)
            score += Mathf.Min(earnings / 100000f * 100f, 150f);

            // 股市得分
            if (stockProfit > 0)
            {
                score += Mathf.Min(stockProfit / 50000f * 50f, 50f);
            }
            else
            {
                score -= Mathf.Min(Mathf.Abs(stockProfit) / 50000f * 30f, 30f);
            }

            // 结束原因修正
            switch (reason)
            {
                case GameOverReason.Retired:
                    score *= 1.2f;
                    break;
                case GameOverReason.Fired:
                case GameOverReason.Bankrupt:
                    score *= 0.5f;
                    break;
                case GameOverReason.Burnout:
                    score *= 0.7f;
                    break;
            }

            // 确定等级
            string rank;
            string comment;
            Color rankColor;

            if (score >= 250)
            {
                rank = "S";
                comment = "传奇人生！你是职场之神！";
                rankColor = new Color(1f, 0.84f, 0f); // 金色
            }
            else if (score >= 200)
            {
                rank = "A";
                comment = "非常出色！你的职业生涯堪称典范。";
                rankColor = UIConfig.Colors.Success;
            }
            else if (score >= 150)
            {
                rank = "B";
                comment = "不错的表现，继续努力！";
                rankColor = UIConfig.Colors.Primary;
            }
            else if (score >= 100)
            {
                rank = "C";
                comment = "普通的职场人生，还有提升空间。";
                rankColor = UIConfig.Colors.Warning;
            }
            else if (score >= 50)
            {
                rank = "D";
                comment = "职场之路充满坎坷，下次会更好。";
                rankColor = new Color(1f, 0.5f, 0f); // 橙色
            }
            else
            {
                rank = "F";
                comment = "这次体验不太顺利，重新来过吧！";
                rankColor = UIConfig.Colors.Danger;
            }

            if (rankText != null)
            {
                rankText.text = rank;
                rankText.color = rankColor;
            }
            if (commentText != null) commentText.text = comment;
        }

        private void ShowDefaultInfo()
        {
            if (titleText != null) titleText.text = "游戏结束";
            if (subtitleText != null) subtitleText.text = "感谢游玩！";
            if (daysPlayedText != null) daysPlayedText.text = "游戏天数: 0 天";
            if (totalEarningsText != null) totalEarningsText.text = "总收入: ¥0";
            if (jobsHeldText != null) jobsHeldText.text = "工作经历: 0 份";
            if (stockProfitText != null) stockProfitText.text = "股市盈亏: ¥0";
            if (rankText != null) rankText.text = "-";
            if (commentText != null) commentText.text = "";
        }

        private void OnRestart()
        {
            // 重置游戏状态
            GameState.Instance?.Reset();

            // 返回简历编辑
            GameManager.Instance?.LoadScene("ResumeEdit");
        }

        private void OnMainMenu()
        {
            // 返回主菜单
            GameManager.Instance?.LoadScene("Landing");
        }
    }
}
