using System;
using System.Collections.Generic;

namespace CareerLife.Data
{
    /// <summary>
    /// 股票数据模型 - 对应 TypeScript 的 StockMarket.ts 中的类型定义
    /// </summary>

    [Serializable]
    public class Stock
    {
        public string Code;           // 股票代码
        public string Name;           // 股票名称
        public string Sector;         // 板块

        // 当前行情
        public float Price;           // 当前价
        public float Open;            // 开盘价
        public float High;            // 最高价
        public float Low;             // 最低价
        public float Close;           // 昨收价
        public int Volume;            // 成交量（手）
        public float Amount;          // 成交额

        // 涨跌信息
        public float Change;          // 涨跌额
        public float ChangePercent;   // 涨跌幅 (%)

        // 限制
        public float LimitUp;         // 涨停价
        public float LimitDown;       // 跌停价
        public bool IsLimitUp;        // 是否涨停
        public bool IsLimitDown;      // 是否跌停
    }

    [Serializable]
    public class KLineData
    {
        public long Time;             // 时间戳
        public float Open;            // 开盘价
        public float High;            // 最高价
        public float Low;             // 最低价
        public float Close;           // 收盘价
        public int Volume;            // 成交量
    }

    [Serializable]
    public class TimeLineData
    {
        public string Time;           // 时间 HH:mm
        public float Price;           // 价格
        public float AvgPrice;        // 均价
        public int Volume;            // 成交量
    }

    [Serializable]
    public class OrderBook
    {
        public List<OrderBookEntry> Asks;  // 卖盘（从低到高）
        public List<OrderBookEntry> Bids;  // 买盘（从高到低）
    }

    [Serializable]
    public class OrderBookEntry
    {
        public float Price;
        public int Volume;
    }

    /// <summary>
    /// 股票初始化数据
    /// </summary>
    public static class StockInitData
    {
        public static readonly List<(string code, string name, string sector, float basePrice)> Stocks = new()
        {
            // 科技板块
            ("TECH001", "云计算科技", "科技", 88.50f),
            ("TECH002", "芯片半导", "科技", 156.20f),
            ("TECH003", "人工智能", "科技", 234.80f),
            ("TECH004", "新能源车", "科技", 445.00f),

            // 金融板块
            ("FINA001", "工商银行", "金融", 4.85f),
            ("FINA002", "平安保险", "金融", 42.30f),
            ("FINA003", "招商银行", "金融", 32.15f),

            // 消费板块
            ("CONS001", "贵州茅台", "消费", 1688.00f),
            ("CONS002", "五粮液", "消费", 142.50f),
            ("CONS003", "海天味业", "消费", 38.90f),

            // 医药板块
            ("MEDI001", "恒瑞医药", "医药", 43.20f),
            ("MEDI002", "药明康德", "医药", 68.50f),

            // 新能源板块
            ("ENER001", "宁德时代", "新能源", 198.00f),
            ("ENER002", "隆基绿能", "新能源", 22.80f),
        };
    }
}
