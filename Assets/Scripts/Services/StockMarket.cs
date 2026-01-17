using System;
using System.Collections.Generic;
using UnityEngine;
using CareerLife.Core;
using CareerLife.Data;

namespace CareerLife.Services
{
    /// <summary>
    /// 股市系统 - 对应 TypeScript 的 StockMarket.ts
    /// 模拟真实股票交易规则：涨跌停、K线、分时、手续费等
    /// </summary>
    public class StockMarket : MonoBehaviour
    {
        public static StockMarket Instance { get; private set; }

        [Header("Settings")]
        [SerializeField] private float updateInterval = 3f;  // 行情更新间隔（秒）

        // 股票数据
        private Dictionary<string, Stock> _stocks = new();
        private Dictionary<string, List<KLineData>> _klineHistory = new();
        private Dictionary<string, List<TimeLineData>> _timelineData = new();

        // 监听器
        private List<Action<List<Stock>>> _listeners = new();

        // 内部状态
        private float _updateTimer;
        private bool _isRunning;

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
            InitializeStocks();
        }

        public void Reset()
        {
            _stocks.Clear();
            _klineHistory.Clear();
            _timelineData.Clear();
            InitializeStocks();
        }

        private void InitializeStocks()
        {
            foreach (var data in StockInitData.Stocks)
            {
                var stock = CreateStock(data.code, data.name, data.sector, data.basePrice);
                _stocks[data.code] = stock;

                // 生成历史K线数据（最近60个交易日）
                GenerateKLineHistory(data.code, data.basePrice, 60);
            }

            Debug.Log($"[StockMarket] Initialized {_stocks.Count} stocks.");
        }

        private Stock CreateStock(string code, string name, string sector, float basePrice)
        {
            float close = basePrice;
            // 随机生成今日开盘价（昨收±2%内）
            float openChange = (UnityEngine.Random.value - 0.5f) * 0.04f;
            float open = Mathf.Round(close * (1 + openChange) * 100) / 100f;

            // 计算涨跌停价（A股涨跌停10%）
            float limitUp = Mathf.Round(close * 1.10f * 100) / 100f;
            float limitDown = Mathf.Round(close * 0.90f * 100) / 100f;

            float price = open;

            return new Stock
            {
                Code = code,
                Name = name,
                Sector = sector,
                Price = price,
                Open = open,
                High = price,
                Low = price,
                Close = close,
                Volume = UnityEngine.Random.Range(10000, 60000),
                Amount = 0,
                Change = Mathf.Round((price - close) * 100) / 100f,
                ChangePercent = Mathf.Round((price - close) / close * 10000) / 100f,
                LimitUp = limitUp,
                LimitDown = limitDown,
                IsLimitUp = false,
                IsLimitDown = false
            };
        }

        private void GenerateKLineHistory(string code, float currentPrice, int days)
        {
            var klines = new List<KLineData>();
            float price = currentPrice * (0.7f + UnityEngine.Random.value * 0.3f);

            long now = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();
            long dayMs = 24 * 60 * 60 * 1000;

            for (int i = days; i > 0; i--)
            {
                float changePercent = (UnityEngine.Random.value - 0.48f) * 0.1f;
                float open = price;
                float close = Mathf.Round(price * (1 + changePercent) * 100) / 100f;

                float volatility = UnityEngine.Random.value * 0.03f + 0.01f;
                float high = Mathf.Round(Mathf.Max(open, close) * (1 + volatility) * 100) / 100f;
                float low = Mathf.Round(Mathf.Min(open, close) * (1 - volatility) * 100) / 100f;

                klines.Add(new KLineData
                {
                    Time = now - i * dayMs,
                    Open = open,
                    High = high,
                    Low = low,
                    Close = close,
                    Volume = UnityEngine.Random.Range(20000, 120000)
                });

                price = close;
            }

            _klineHistory[code] = klines;
        }

        #region Market Control

        public void StartMarket()
        {
            _isRunning = true;
            _updateTimer = 0f;
            Debug.Log("[StockMarket] Market started.");
        }

        public void StopMarket()
        {
            _isRunning = false;
            Debug.Log("[StockMarket] Market stopped.");
        }

        private void Update()
        {
            if (!_isRunning) return;

            _updateTimer += Time.deltaTime;
            if (_updateTimer >= updateInterval)
            {
                _updateTimer = 0f;
                UpdatePrices();
            }
        }

        private void UpdatePrices()
        {
            foreach (var stock in _stocks.Values)
            {
                // 如果已涨停或跌停，有小概率开板
                if (stock.IsLimitUp || stock.IsLimitDown)
                {
                    if (UnityEngine.Random.value < 0.05f)
                    {
                        stock.IsLimitUp = false;
                        stock.IsLimitDown = false;
                    }
                    else
                    {
                        continue;
                    }
                }

                // 随机涨跌（-1% 到 +1%）
                float volatility = (UnityEngine.Random.value - 0.5f) * 0.02f;
                float newPrice = stock.Price * (1 + volatility);

                // 涨跌停限制
                if (newPrice >= stock.LimitUp)
                {
                    newPrice = stock.LimitUp;
                    stock.IsLimitUp = true;
                }
                else if (newPrice <= stock.LimitDown)
                {
                    newPrice = stock.LimitDown;
                    stock.IsLimitDown = true;
                }

                newPrice = Mathf.Round(newPrice * 100) / 100f;

                // 更新股票数据
                stock.Price = newPrice;
                stock.High = Mathf.Max(stock.High, newPrice);
                stock.Low = Mathf.Min(stock.Low, newPrice);
                stock.Change = Mathf.Round((newPrice - stock.Close) * 100) / 100f;
                stock.ChangePercent = Mathf.Round((newPrice - stock.Close) / stock.Close * 10000) / 100f;
                stock.Volume += UnityEngine.Random.Range(0, 1000);
                stock.Amount = stock.Volume * stock.Price;

                // 更新分时数据
                UpdateTimeline(stock);
            }

            // 更新玩家持仓价格
            var gameState = GameState.Instance;
            if (gameState != null)
            {
                foreach (var position in gameState.Positions)
                {
                    if (_stocks.TryGetValue(position.Code, out var stock))
                    {
                        gameState.UpdatePositionPrice(position.Code, stock.Price);
                    }
                }
            }

            // 通知监听者
            NotifyListeners();
            GameEvents.OnMarketUpdate?.Invoke();
        }

        private void UpdateTimeline(Stock stock)
        {
            if (!_timelineData.TryGetValue(stock.Code, out var timeline))
            {
                timeline = new List<TimeLineData>();
                _timelineData[stock.Code] = timeline;
            }

            string timeStr = DateTime.Now.ToString("HH:mm");

            // 计算均价
            float totalAmount = 0f;
            int totalVolume = 0;
            foreach (var t in timeline)
            {
                totalAmount += t.Price * t.Volume;
                totalVolume += t.Volume;
            }
            totalAmount += stock.Price * 100;
            totalVolume += 100;
            float avgPrice = totalAmount / totalVolume;

            timeline.Add(new TimeLineData
            {
                Time = timeStr,
                Price = stock.Price,
                AvgPrice = Mathf.Round(avgPrice * 100) / 100f,
                Volume = UnityEngine.Random.Range(100, 600)
            });

            // 只保留最近240条
            while (timeline.Count > 240)
            {
                timeline.RemoveAt(0);
            }
        }

        #endregion

        #region Getters

        public List<Stock> GetAllStocks()
        {
            return new List<Stock>(_stocks.Values);
        }

        public Stock GetStock(string code)
        {
            return _stocks.TryGetValue(code, out var stock) ? stock : null;
        }

        public List<Stock> GetStocksBySector(string sector)
        {
            var result = new List<Stock>();
            foreach (var stock in _stocks.Values)
            {
                if (stock.Sector == sector)
                {
                    result.Add(stock);
                }
            }
            return result;
        }

        public List<Stock> GetTopGainers(int limit = 10)
        {
            var stocks = GetAllStocks();
            stocks.Sort((a, b) => b.ChangePercent.CompareTo(a.ChangePercent));
            return stocks.GetRange(0, Mathf.Min(limit, stocks.Count));
        }

        public List<Stock> GetTopLosers(int limit = 10)
        {
            var stocks = GetAllStocks();
            stocks.Sort((a, b) => a.ChangePercent.CompareTo(b.ChangePercent));
            return stocks.GetRange(0, Mathf.Min(limit, stocks.Count));
        }

        public List<KLineData> GetKLineData(string code, string period = "day")
        {
            if (!_klineHistory.TryGetValue(code, out var dailyData))
            {
                return new List<KLineData>();
            }

            if (period == "day")
            {
                return new List<KLineData>(dailyData);
            }

            // 周K或月K需要合并数据
            var mergedData = new List<KLineData>();
            int periodDays = period == "week" ? 5 : 20;

            for (int i = 0; i < dailyData.Count; i += periodDays)
            {
                int end = Mathf.Min(i + periodDays, dailyData.Count);
                if (i >= end) continue;

                float high = float.MinValue;
                float low = float.MaxValue;
                int volume = 0;

                for (int j = i; j < end; j++)
                {
                    high = Mathf.Max(high, dailyData[j].High);
                    low = Mathf.Min(low, dailyData[j].Low);
                    volume += dailyData[j].Volume;
                }

                mergedData.Add(new KLineData
                {
                    Time = dailyData[i].Time,
                    Open = dailyData[i].Open,
                    High = high,
                    Low = low,
                    Close = dailyData[end - 1].Close,
                    Volume = volume
                });
            }

            return mergedData;
        }

        public List<TimeLineData> GetTimelineData(string code)
        {
            return _timelineData.TryGetValue(code, out var data) ? new List<TimeLineData>(data) : new List<TimeLineData>();
        }

        public OrderBook GetOrderBook(string code)
        {
            if (!_stocks.TryGetValue(code, out var stock))
            {
                return new OrderBook { Asks = new List<OrderBookEntry>(), Bids = new List<OrderBookEntry>() };
            }

            var asks = new List<OrderBookEntry>();
            var bids = new List<OrderBookEntry>();

            // 生成5档卖盘
            for (int i = 1; i <= 5; i++)
            {
                float price = Mathf.Round((stock.Price + i * 0.01f) * 100) / 100f;
                if (price <= stock.LimitUp)
                {
                    asks.Add(new OrderBookEntry
                    {
                        Price = price,
                        Volume = UnityEngine.Random.Range(100, 5100)
                    });
                }
            }

            // 生成5档买盘
            for (int i = 1; i <= 5; i++)
            {
                float price = Mathf.Round((stock.Price - i * 0.01f) * 100) / 100f;
                if (price >= stock.LimitDown)
                {
                    bids.Add(new OrderBookEntry
                    {
                        Price = price,
                        Volume = UnityEngine.Random.Range(100, 5100)
                    });
                }
            }

            return new OrderBook { Asks = asks, Bids = bids };
        }

        public List<string> GetSectors()
        {
            var sectors = new HashSet<string>();
            foreach (var stock in _stocks.Values)
            {
                sectors.Add(stock.Sector);
            }
            return new List<string>(sectors);
        }

        public List<Stock> SearchStocks(string keyword)
        {
            var result = new List<Stock>();
            string lowerKeyword = keyword.ToLower();
            foreach (var stock in _stocks.Values)
            {
                if (stock.Code.ToLower().Contains(lowerKeyword) ||
                    stock.Name.ToLower().Contains(lowerKeyword))
                {
                    result.Add(stock);
                }
            }
            return result;
        }

        #endregion

        #region Listeners

        public void OnUpdate(Action<List<Stock>> callback)
        {
            _listeners.Add(callback);
        }

        public void OffUpdate(Action<List<Stock>> callback)
        {
            _listeners.Remove(callback);
        }

        private void NotifyListeners()
        {
            var stocks = GetAllStocks();
            foreach (var listener in _listeners)
            {
                listener?.Invoke(stocks);
            }
        }

        #endregion
    }
}
