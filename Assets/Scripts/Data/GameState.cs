using System;
using System.Collections.Generic;
using UnityEngine;
using CareerLife.Core;

namespace CareerLife.Data
{
    /// <summary>
    /// 游戏状态管理器 - 对应 TypeScript 的 GameState.ts
    /// 管理所有游戏数据：玩家信息、时间、金钱、持仓等
    /// </summary>
    public class GameState : MonoBehaviour
    {
        public static GameState Instance { get; private set; }

        // 玩家信息
        public PlayerInfo Player { get; private set; }

        // 资金账户
        public Account Account { get; private set; }

        // 股票持仓
        public List<StockPosition> Positions { get; private set; }

        // NPC 关系
        public Dictionary<string, NPCRelationship> Relationships { get; private set; }

        // 任务列表
        public List<GameTask> Tasks { get; private set; }

        // 游戏时间
        public GameTime Time { get; private set; }

        // 设置
        public GameSettings Settings { get; private set; }

        // 时间流逝
        private float _timeAccumulator;
        private bool _isTimeRunning;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }

        public void Initialize()
        {
            Reset();
        }

        public void Reset()
        {
            Player = new PlayerInfo
            {
                Name = "新员工",
                Position = "实习生",
                Salary = 5000,
                Day = 1,
                Skills = new Skills
                {
                    Communication = 30,
                    Technical = 40,
                    Management = 20
                }
            };

            Account = new Account
            {
                Cash = 10000f,
                StockValue = 0f,
                TotalAssets = 10000f,
                TodayProfit = 0f,
                TotalProfit = 0f
            };

            Positions = new List<StockPosition>();

            Relationships = new Dictionary<string, NPCRelationship>
            {
                ["张经理"] = new NPCRelationship { Name = "张经理", Favorability = 0, Interactions = 0, LastChat = "" },
                ["李同事"] = new NPCRelationship { Name = "李同事", Favorability = 10, Interactions = 0, LastChat = "" },
                ["王前辈"] = new NPCRelationship { Name = "王前辈", Favorability = 5, Interactions = 0, LastChat = "" }
            };

            Tasks = new List<GameTask>();

            Time = new GameTime
            {
                Day = 1,
                Hour = 9,
                Minute = 0,
                Weekday = 1
            };

            Settings = new GameSettings
            {
                SoundEnabled = true,
                MusicEnabled = true,
                AutoSave = true
            };
        }

        #region Time System

        public void StartTime()
        {
            _isTimeRunning = true;
        }

        public void StopTime()
        {
            _isTimeRunning = false;
        }

        private void Update()
        {
            if (!_isTimeRunning) return;

            // 每秒游戏时间流逝 5 分钟
            _timeAccumulator += UnityEngine.Time.deltaTime;
            if (_timeAccumulator >= 1f)
            {
                _timeAccumulator = 0f;
                AdvanceTime(5);
            }
        }

        public void AdvanceTime(int minutes)
        {
            Time.Minute += minutes;

            while (Time.Minute >= 60)
            {
                Time.Minute -= 60;
                Time.Hour++;
            }

            // 下班时间检查 (18:00)
            if (Time.Hour >= 18)
            {
                EndDay();
                return;
            }

            GameEvents.OnTimeChanged?.Invoke(Time.Hour, Time.Minute);
        }

        private void EndDay()
        {
            GameEvents.OnDayEnd?.Invoke();

            // 发工资（每月第1天，每月30天）
            if (Time.Day % 30 == 0)
            {
                AddCash(Player.Salary, "工资收入");
            }

            // 进入新的一天
            Time.Day++;
            Time.Hour = 9;
            Time.Minute = 0;
            Time.Weekday = (Time.Weekday % 7) + 1;

            // 重置今日盈亏
            Account.TodayProfit = 0;

            Player.Day++;

            GameEvents.OnDayChanged?.Invoke(Time.Day);
            GameEvents.OnDayStart?.Invoke();
        }

        public string GetFormattedTime()
        {
            string[] weekdays = { "", "周一", "周二", "周三", "周四", "周五", "周六", "周日" };
            return $"第{Time.Day}天 {weekdays[Time.Weekday]} {Time.Hour:D2}:{Time.Minute:D2}";
        }

        #endregion

        #region Money System

        public Account GetAccount() => Account;

        public bool AddCash(float amount, string reason)
        {
            Account.Cash += amount;
            UpdateTotalAssets();
            GameEvents.OnMoneyChanged?.Invoke(amount, reason);
            return true;
        }

        public bool DeductCash(float amount, string reason)
        {
            if (Account.Cash < amount)
            {
                return false;
            }
            Account.Cash -= amount;
            UpdateTotalAssets();
            GameEvents.OnMoneyChanged?.Invoke(-amount, reason);
            return true;
        }

        private void UpdateTotalAssets()
        {
            float stockValue = 0f;
            foreach (var pos in Positions)
            {
                stockValue += pos.CurrentPrice * pos.Quantity;
            }
            Account.StockValue = stockValue;
            Account.TotalAssets = Account.Cash + stockValue;
            GameEvents.OnTotalAssetsChanged?.Invoke(Account.TotalAssets);
        }

        #endregion

        #region Stock Position System

        public List<StockPosition> GetPositions() => new List<StockPosition>(Positions);

        public StockPosition GetPosition(string code)
        {
            return Positions.Find(p => p.Code == code);
        }

        public void UpdatePositionPrice(string code, float newPrice)
        {
            var position = Positions.Find(p => p.Code == code);
            if (position != null)
            {
                position.CurrentPrice = newPrice;
                position.Profit = (newPrice - position.CostPrice) * position.Quantity;
                position.ProfitRate = (newPrice - position.CostPrice) / position.CostPrice;
                UpdateTotalAssets();
            }
        }

        public (bool success, string message) BuyStock(string code, string name, float price, int quantity)
        {
            // 必须是100的整数倍
            if (quantity % 100 != 0)
            {
                return (false, "买入数量必须是100的整数倍");
            }

            // 计算费用（含手续费）
            float commission = Mathf.Max(price * quantity * 0.0003f, 5f);
            float totalCost = price * quantity + commission;

            if (Account.Cash < totalCost)
            {
                return (false, "可用资金不足");
            }

            // 扣除资金
            Account.Cash -= totalCost;

            // 更新持仓
            var existingPosition = Positions.Find(p => p.Code == code);
            if (existingPosition != null)
            {
                // 计算新的成本价（加权平均）
                int totalQuantity = existingPosition.Quantity + quantity;
                float totalCostValue = existingPosition.CostPrice * existingPosition.Quantity + price * quantity;
                existingPosition.CostPrice = totalCostValue / totalQuantity;
                existingPosition.Quantity = totalQuantity;
                existingPosition.CurrentPrice = price;
                existingPosition.Profit = (price - existingPosition.CostPrice) * totalQuantity;
                existingPosition.ProfitRate = (price - existingPosition.CostPrice) / existingPosition.CostPrice;
            }
            else
            {
                Positions.Add(new StockPosition
                {
                    Code = code,
                    Name = name,
                    Quantity = quantity,
                    CostPrice = price,
                    CurrentPrice = price,
                    Profit = 0,
                    ProfitRate = 0
                });
            }

            UpdateTotalAssets();
            GameEvents.OnStockBought?.Invoke(code, quantity, price);

            return (true, $"成功买入 {name} {quantity}股，成交价 {price:F2}");
        }

        public (bool success, string message) SellStock(string code, float price, int quantity)
        {
            var position = Positions.Find(p => p.Code == code);

            if (position == null)
            {
                return (false, "没有该股票持仓");
            }

            if (quantity % 100 != 0)
            {
                return (false, "卖出数量必须是100的整数倍");
            }

            if (position.Quantity < quantity)
            {
                return (false, "持仓数量不足");
            }

            // 计算费用
            float commission = Mathf.Max(price * quantity * 0.0003f, 5f);
            float stampTax = price * quantity * 0.001f;
            float totalFee = commission + stampTax;
            float revenue = price * quantity - totalFee;

            // 计算盈亏
            float costValue = position.CostPrice * quantity;
            float profit = revenue - costValue;

            // 更新今日盈亏
            Account.TodayProfit += profit;
            Account.TotalProfit += profit;

            // 增加资金
            Account.Cash += revenue;

            // 更新持仓
            position.Quantity -= quantity;
            if (position.Quantity == 0)
            {
                Positions.Remove(position);
            }

            UpdateTotalAssets();
            GameEvents.OnStockSold?.Invoke(code, quantity, price);

            string profitText = profit >= 0 ? $"盈利 ¥{profit:F2}" : $"亏损 ¥{Mathf.Abs(profit):F2}";
            return (true, $"成功卖出 {position.Name} {quantity}股，{profitText}");
        }

        #endregion

        #region Relationship System

        public void UpdateRelationship(string npcName, int change, string lastChat = null)
        {
            if (Relationships.TryGetValue(npcName, out var rel))
            {
                rel.Favorability = Mathf.Clamp(rel.Favorability + change, -100, 100);
                rel.Interactions++;
                if (!string.IsNullOrEmpty(lastChat))
                {
                    rel.LastChat = lastChat;
                }
                GameEvents.OnRelationshipChanged?.Invoke(npcName, change);
            }
        }

        public NPCRelationship GetRelationship(string npcName)
        {
            return Relationships.TryGetValue(npcName, out var rel) ? rel : null;
        }

        #endregion

        #region Task System

        public void AddTask(GameTask task)
        {
            Tasks.Add(task);
        }

        public void UpdateTaskProgress(string taskId, int progress)
        {
            var task = Tasks.Find(t => t.Id == taskId);
            if (task != null)
            {
                task.Progress = Mathf.Min(100, progress);
                if (task.Progress >= 100)
                {
                    task.Status = TaskStatus.Completed;
                    AddCash(task.Reward, $"完成任务: {task.Title}");
                    GameEvents.OnTaskCompleted?.Invoke(taskId);
                }
            }
        }

        public List<GameTask> GetTodayTasks()
        {
            return Tasks.FindAll(t => t.Status != TaskStatus.Completed && t.Status != TaskStatus.Failed);
        }

        #endregion

        #region Player Info

        public PlayerInfo GetPlayer() => Player;

        public void SetPlayerName(string name)
        {
            Player.Name = name;
        }

        public GameTime GetGameTime() => Time;

        #endregion
    }

    #region Data Classes

    [Serializable]
    public class PlayerInfo
    {
        public string Name;
        public string Position;
        public float Salary;
        public int Day;
        public Skills Skills;
    }

    [Serializable]
    public class Skills
    {
        public int Communication;  // 沟通能力 0-100
        public int Technical;      // 技术能力 0-100
        public int Management;     // 管理能力 0-100
    }

    [Serializable]
    public class Account
    {
        public float Cash;
        public float StockValue;
        public float TotalAssets;
        public float TodayProfit;
        public float TotalProfit;
    }

    [Serializable]
    public class StockPosition
    {
        public string Code;
        public string Name;
        public int Quantity;
        public float CostPrice;
        public float CurrentPrice;
        public float Profit;
        public float ProfitRate;
    }

    [Serializable]
    public class NPCRelationship
    {
        public string Name;
        public int Favorability;  // -100 到 100
        public int Interactions;
        public string LastChat;
    }

    [Serializable]
    public class GameTask
    {
        public string Id;
        public string Title;
        public string Description;
        public TaskType Type;
        public TaskDifficulty Difficulty;
        public float Reward;
        public string Deadline;
        public TaskStatus Status;
        public int Progress;  // 0-100
    }

    public enum TaskType
    {
        Document,
        Meeting,
        Communication,
        Emergency
    }

    public enum TaskDifficulty
    {
        Easy,
        Medium,
        Hard
    }

    public enum TaskStatus
    {
        Pending,
        InProgress,
        Completed,
        Failed
    }

    [Serializable]
    public class GameTime
    {
        public int Day;
        public int Hour;
        public int Minute;
        public int Weekday;  // 1-7, 1=周一
    }

    [Serializable]
    public class GameSettings
    {
        public bool SoundEnabled;
        public bool MusicEnabled;
        public bool AutoSave;
    }

    #endregion
}
