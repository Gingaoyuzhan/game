using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using CareerLife.Core;
using CareerLife.Data;
using CareerLife.Services;

namespace CareerLife.UI.Panels
{
    /// <summary>
    /// 股票交易面板 - 对应 TypeScript 的 StockScene.ts
    /// </summary>
    public class StockPanel : MonoBehaviour
    {
        [Header("账户信息")]
        [SerializeField] private TextMeshProUGUI cashText;
        [SerializeField] private TextMeshProUGUI totalAssetsText;
        [SerializeField] private TextMeshProUGUI profitText;

        [Header("股票列表")]
        [SerializeField] private Transform stockListContent;
        [SerializeField] private GameObject stockItemPrefab;

        [Header("K线图区域")]
        [SerializeField] private RawImage chartImage;
        [SerializeField] private TextMeshProUGUI stockNameText;
        [SerializeField] private TextMeshProUGUI stockPriceText;
        [SerializeField] private TextMeshProUGUI stockChangeText;

        [Header("交易面板")]
        [SerializeField] private TMP_InputField quantityInput;
        [SerializeField] private TextMeshProUGUI estimatedCostText;
        [SerializeField] private Button buyButton;
        [SerializeField] private Button sellButton;
        [SerializeField] private Slider quantitySlider;

        [Header("持仓列表")]
        [SerializeField] private Transform positionListContent;
        [SerializeField] private GameObject positionItemPrefab;

        [Header("导航")]
        [SerializeField] private Button backButton;
        [SerializeField] private Button refreshButton;

        [Header("图表切换")]
        [SerializeField] private Button klineButton;
        [SerializeField] private Button timelineButton;

        private Stock _selectedStock;
        private List<GameObject> _stockItems = new();
        private List<GameObject> _positionItems = new();
        private bool _showKLine = true;

        private void Start()
        {
            InitializeUI();
            LoadStockData();
            UpdateAccountInfo();
        }

        private void OnEnable()
        {
            // 订阅股市更新事件
            GameEvents.OnStockPriceUpdate += OnStockPriceUpdate;
        }

        private void OnDisable()
        {
            GameEvents.OnStockPriceUpdate -= OnStockPriceUpdate;
        }

        private void InitializeUI()
        {
            if (buyButton != null) buyButton.onClick.AddListener(OnBuy);
            if (sellButton != null) sellButton.onClick.AddListener(OnSell);
            if (backButton != null) backButton.onClick.AddListener(OnBack);
            if (refreshButton != null) refreshButton.onClick.AddListener(RefreshData);

            if (klineButton != null) klineButton.onClick.AddListener(() => SwitchChartMode(true));
            if (timelineButton != null) timelineButton.onClick.AddListener(() => SwitchChartMode(false));

            if (quantityInput != null)
            {
                quantityInput.onValueChanged.AddListener(_ => UpdateEstimatedCost());
            }

            if (quantitySlider != null)
            {
                quantitySlider.onValueChanged.AddListener(value =>
                {
                    if (quantityInput != null)
                    {
                        quantityInput.text = Mathf.RoundToInt(value).ToString();
                    }
                });
            }
        }

        private void LoadStockData()
        {
            var market = StockMarket.Instance;
            if (market == null) return;

            // 清空现有列表
            foreach (var item in _stockItems) Destroy(item);
            _stockItems.Clear();

            // 创建股票列表项
            var stocks = market.GetAllStocks();
            foreach (var stock in stocks)
            {
                CreateStockItem(stock);
            }

            // 默认选中第一个
            if (stocks.Count > 0)
            {
                SelectStock(stocks[0]);
            }

            UpdatePositionList();
        }

        private void CreateStockItem(Stock stock)
        {
            if (stockItemPrefab == null || stockListContent == null) return;

            var item = Instantiate(stockItemPrefab, stockListContent);
            _stockItems.Add(item);

            // 设置股票信息
            var nameText = item.transform.Find("Name")?.GetComponent<TextMeshProUGUI>();
            var priceText = item.transform.Find("Price")?.GetComponent<TextMeshProUGUI>();
            var changeText = item.transform.Find("Change")?.GetComponent<TextMeshProUGUI>();

            if (nameText != null) nameText.text = $"{stock.Name}\n<size=10>{stock.Code}</size>";
            if (priceText != null) priceText.text = $"¥{stock.CurrentPrice:F2}";

            float changePercent = stock.ChangePercent;
            if (changeText != null)
            {
                string sign = changePercent >= 0 ? "+" : "";
                changeText.text = $"{sign}{changePercent:F2}%";
                changeText.color = changePercent >= 0 ? UIConfig.Colors.Success : UIConfig.Colors.Danger;
            }

            // 点击选择
            var button = item.GetComponent<Button>();
            if (button != null)
            {
                Stock s = stock; // 捕获变量
                button.onClick.AddListener(() => SelectStock(s));
            }
        }

        private void SelectStock(Stock stock)
        {
            _selectedStock = stock;

            // 更新详情
            if (stockNameText != null) stockNameText.text = $"{stock.Name} ({stock.Code})";
            if (stockPriceText != null) stockPriceText.text = $"¥{stock.CurrentPrice:F2}";

            float changePercent = stock.ChangePercent;
            if (stockChangeText != null)
            {
                string sign = changePercent >= 0 ? "+" : "";
                stockChangeText.text = $"{sign}{changePercent:F2}%";
                stockChangeText.color = changePercent >= 0 ? UIConfig.Colors.Success : UIConfig.Colors.Danger;
            }

            // 更新滑块范围
            UpdateSliderRange();

            // 绘制图表
            DrawChart();
        }

        private void DrawChart()
        {
            if (_selectedStock == null || chartImage == null) return;

            // 创建图表纹理
            int width = 400;
            int height = 200;
            Texture2D texture = new Texture2D(width, height);

            // 清空背景
            Color bgColor = new Color(0.1f, 0.1f, 0.15f);
            for (int x = 0; x < width; x++)
            {
                for (int y = 0; y < height; y++)
                {
                    texture.SetPixel(x, y, bgColor);
                }
            }

            var market = StockMarket.Instance;
            if (market == null)
            {
                texture.Apply();
                chartImage.texture = texture;
                return;
            }

            if (_showKLine)
            {
                DrawKLineChart(texture, width, height);
            }
            else
            {
                DrawTimeLineChart(texture, width, height);
            }

            texture.Apply();
            chartImage.texture = texture;
        }

        private void DrawKLineChart(Texture2D texture, int width, int height)
        {
            var market = StockMarket.Instance;
            var klines = market.GetKLineData(_selectedStock.Code, 30);
            if (klines == null || klines.Count == 0) return;

            // 找出价格范围
            float minPrice = float.MaxValue;
            float maxPrice = float.MinValue;
            foreach (var kline in klines)
            {
                minPrice = Mathf.Min(minPrice, kline.Low);
                maxPrice = Mathf.Max(maxPrice, kline.High);
            }
            float priceRange = maxPrice - minPrice;
            if (priceRange < 0.01f) priceRange = 1f;

            // 绘制K线
            int barWidth = width / (klines.Count + 2);
            int padding = 10;

            for (int i = 0; i < klines.Count; i++)
            {
                var kline = klines[i];
                int x = padding + i * barWidth + barWidth / 2;

                // 计算Y坐标
                int openY = padding + (int)((kline.Open - minPrice) / priceRange * (height - 2 * padding));
                int closeY = padding + (int)((kline.Close - minPrice) / priceRange * (height - 2 * padding));
                int highY = padding + (int)((kline.High - minPrice) / priceRange * (height - 2 * padding));
                int lowY = padding + (int)((kline.Low - minPrice) / priceRange * (height - 2 * padding));

                Color color = kline.Close >= kline.Open ? UIConfig.Colors.Success : UIConfig.Colors.Danger;

                // 绘制影线
                DrawLine(texture, x, lowY, x, highY, color);

                // 绘制实体
                int bodyTop = Mathf.Max(openY, closeY);
                int bodyBottom = Mathf.Min(openY, closeY);
                for (int bx = x - barWidth / 4; bx <= x + barWidth / 4; bx++)
                {
                    for (int by = bodyBottom; by <= bodyTop; by++)
                    {
                        if (bx >= 0 && bx < width && by >= 0 && by < height)
                        {
                            texture.SetPixel(bx, by, color);
                        }
                    }
                }
            }
        }

        private void DrawTimeLineChart(Texture2D texture, int width, int height)
        {
            var market = StockMarket.Instance;
            var timeline = market.GetTimeLineData(_selectedStock.Code);
            if (timeline == null || timeline.Count == 0) return;

            // 找出价格范围
            float minPrice = float.MaxValue;
            float maxPrice = float.MinValue;
            foreach (var point in timeline)
            {
                minPrice = Mathf.Min(minPrice, point.Price);
                maxPrice = Mathf.Max(maxPrice, point.Price);
            }
            float priceRange = maxPrice - minPrice;
            if (priceRange < 0.01f) priceRange = 1f;

            int padding = 10;
            float xStep = (width - 2 * padding) / (float)(timeline.Count - 1);

            // 绘制分时线
            for (int i = 1; i < timeline.Count; i++)
            {
                int x1 = padding + (int)((i - 1) * xStep);
                int x2 = padding + (int)(i * xStep);
                int y1 = padding + (int)((timeline[i - 1].Price - minPrice) / priceRange * (height - 2 * padding));
                int y2 = padding + (int)((timeline[i].Price - minPrice) / priceRange * (height - 2 * padding));

                DrawLine(texture, x1, y1, x2, y2, UIConfig.Colors.Primary);
            }
        }

        private void DrawLine(Texture2D texture, int x0, int y0, int x1, int y1, Color color)
        {
            int dx = Mathf.Abs(x1 - x0);
            int dy = Mathf.Abs(y1 - y0);
            int sx = x0 < x1 ? 1 : -1;
            int sy = y0 < y1 ? 1 : -1;
            int err = dx - dy;

            while (true)
            {
                if (x0 >= 0 && x0 < texture.width && y0 >= 0 && y0 < texture.height)
                {
                    texture.SetPixel(x0, y0, color);
                }

                if (x0 == x1 && y0 == y1) break;
                int e2 = 2 * err;
                if (e2 > -dy) { err -= dy; x0 += sx; }
                if (e2 < dx) { err += dx; y0 += sy; }
            }
        }

        private void SwitchChartMode(bool showKLine)
        {
            _showKLine = showKLine;

            // 更新按钮状态
            if (klineButton != null)
            {
                var colors = klineButton.colors;
                colors.normalColor = showKLine ? UIConfig.Colors.Primary : Color.gray;
                klineButton.colors = colors;
            }
            if (timelineButton != null)
            {
                var colors = timelineButton.colors;
                colors.normalColor = !showKLine ? UIConfig.Colors.Primary : Color.gray;
                timelineButton.colors = colors;
            }

            DrawChart();
        }

        private void UpdateSliderRange()
        {
            if (_selectedStock == null || quantitySlider == null) return;

            var account = GameState.Instance?.GetAccount();
            if (account == null) return;

            // 最大可买数量（以100股为单位）
            int maxBuy = Mathf.FloorToInt(account.Cash / _selectedStock.CurrentPrice / 100) * 100;
            maxBuy = Mathf.Max(100, maxBuy);

            quantitySlider.minValue = 100;
            quantitySlider.maxValue = maxBuy;
            quantitySlider.value = 100;

            if (quantityInput != null) quantityInput.text = "100";
        }

        private void UpdateEstimatedCost()
        {
            if (_selectedStock == null || estimatedCostText == null) return;

            if (int.TryParse(quantityInput?.text, out int quantity))
            {
                float cost = quantity * _selectedStock.CurrentPrice;
                estimatedCostText.text = $"预估金额: ¥{cost:N2}";
            }
        }

        private void UpdateAccountInfo()
        {
            var account = GameState.Instance?.GetAccount();
            if (account == null) return;

            if (cashText != null) cashText.text = $"可用资金: ¥{account.Cash:N2}";

            // 计算总资产
            float totalAssets = account.Cash;
            float totalProfit = 0;

            var positions = GameState.Instance?.GetPositions();
            var market = StockMarket.Instance;

            if (positions != null && market != null)
            {
                foreach (var pos in positions)
                {
                    var stock = market.GetStock(pos.Code);
                    if (stock != null)
                    {
                        float value = pos.Quantity * stock.CurrentPrice;
                        totalAssets += value;
                        totalProfit += value - pos.Quantity * pos.CostPrice;
                    }
                }
            }

            if (totalAssetsText != null) totalAssetsText.text = $"总资产: ¥{totalAssets:N2}";

            if (profitText != null)
            {
                string sign = totalProfit >= 0 ? "+" : "";
                profitText.text = $"盈亏: {sign}¥{totalProfit:N2}";
                profitText.color = totalProfit >= 0 ? UIConfig.Colors.Success : UIConfig.Colors.Danger;
            }
        }

        private void UpdatePositionList()
        {
            // 清空现有列表
            foreach (var item in _positionItems) Destroy(item);
            _positionItems.Clear();

            var positions = GameState.Instance?.GetPositions();
            if (positions == null || positionItemPrefab == null || positionListContent == null) return;

            var market = StockMarket.Instance;

            foreach (var pos in positions)
            {
                if (pos.Quantity <= 0) continue;

                var item = Instantiate(positionItemPrefab, positionListContent);
                _positionItems.Add(item);

                var stock = market?.GetStock(pos.Code);
                float currentPrice = stock?.CurrentPrice ?? pos.CostPrice;
                float profit = (currentPrice - pos.CostPrice) * pos.Quantity;
                float profitPercent = (currentPrice - pos.CostPrice) / pos.CostPrice * 100;

                var nameText = item.transform.Find("Name")?.GetComponent<TextMeshProUGUI>();
                var quantityText = item.transform.Find("Quantity")?.GetComponent<TextMeshProUGUI>();
                var profitText = item.transform.Find("Profit")?.GetComponent<TextMeshProUGUI>();

                if (nameText != null) nameText.text = pos.Name;
                if (quantityText != null) quantityText.text = $"{pos.Quantity}股";
                if (profitText != null)
                {
                    string sign = profit >= 0 ? "+" : "";
                    profitText.text = $"{sign}{profitPercent:F2}%";
                    profitText.color = profit >= 0 ? UIConfig.Colors.Success : UIConfig.Colors.Danger;
                }
            }
        }

        private void OnBuy()
        {
            if (_selectedStock == null) return;

            if (!int.TryParse(quantityInput?.text, out int quantity) || quantity <= 0)
            {
                NotificationManager.Instance?.Warning("提示", "请输入有效数量");
                return;
            }

            var market = StockMarket.Instance;
            if (market == null) return;

            bool success = market.Buy(_selectedStock.Code, quantity);
            if (success)
            {
                NotificationManager.Instance?.Success("买入成功",
                    $"成功买入 {_selectedStock.Name} {quantity}股");
                UpdateAccountInfo();
                UpdatePositionList();
                UpdateSliderRange();
            }
            else
            {
                NotificationManager.Instance?.Error("买入失败", "资金不足或数量无效");
            }
        }

        private void OnSell()
        {
            if (_selectedStock == null) return;

            if (!int.TryParse(quantityInput?.text, out int quantity) || quantity <= 0)
            {
                NotificationManager.Instance?.Warning("提示", "请输入有效数量");
                return;
            }

            var market = StockMarket.Instance;
            if (market == null) return;

            bool success = market.Sell(_selectedStock.Code, quantity);
            if (success)
            {
                NotificationManager.Instance?.Success("卖出成功",
                    $"成功卖出 {_selectedStock.Name} {quantity}股");
                UpdateAccountInfo();
                UpdatePositionList();
            }
            else
            {
                NotificationManager.Instance?.Error("卖出失败", "持仓不足");
            }
        }

        private void OnStockPriceUpdate(string code, float newPrice)
        {
            // 更新列表中的价格
            LoadStockData();

            // 如果是当前选中的股票，更新详情
            if (_selectedStock != null && _selectedStock.Code == code)
            {
                SelectStock(_selectedStock);
            }

            UpdateAccountInfo();
        }

        private void RefreshData()
        {
            var market = StockMarket.Instance;
            market?.UpdatePrices();

            LoadStockData();
            UpdateAccountInfo();
            UpdatePositionList();

            NotificationManager.Instance?.Info("刷新", "市场数据已更新");
        }

        private void OnBack()
        {
            GameManager.Instance?.LoadScene("JobHunt");
        }
    }
}
