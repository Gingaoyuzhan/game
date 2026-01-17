using UnityEngine;

namespace CareerLife.UI
{
    /// <summary>
    /// UI 配置常量 - 对应 TypeScript 的 UIConfig.ts
    /// 定义颜色、字体、间距等
    /// </summary>
    public static class UIConfig
    {
        #region Colors

        public static class Colors
        {
            // 背景色
            public static readonly Color Bg = HexToColor("#050505");
            public static readonly Color BgPanel = HexToColor("#0a0a0c");
            public static readonly Color BgCard = HexToColor("#18181b");

            // 主题色
            public static readonly Color Primary = HexToColor("#6366f1");      // 靛蓝
            public static readonly Color Secondary = HexToColor("#8b5cf6");    // 紫色
            public static readonly Color Accent = HexToColor("#06b6d4");       // 青色

            // 功能色
            public static readonly Color Success = HexToColor("#10b981");      // 绿色
            public static readonly Color Warning = HexToColor("#f59e0b");      // 橙色
            public static readonly Color Danger = HexToColor("#ef4444");       // 红色

            // 文字色
            public static readonly Color TextMain = HexToColor("#ffffff");
            public static readonly Color TextSecondary = HexToColor("#a1a1aa");
            public static readonly Color TextMuted = HexToColor("#71717a");

            // 边框色
            public static readonly Color BorderLight = HexToColor("#27272a");
            public static readonly Color BorderMedium = HexToColor("#3f3f46");

            // Panel 色
            public static readonly Color Panel = HexToColor("#18181b");
        }

        #endregion

        #region Fonts

        public static class Fonts
        {
            public const string Main = "Inter";
            public const string Mono = "JetBrains Mono";
        }

        #endregion

        #region Spacing

        public static class Spacing
        {
            public const float Xs = 4f;
            public const float Sm = 8f;
            public const float Md = 16f;
            public const float Lg = 24f;
            public const float Xl = 32f;
            public const float CardGap = 24f;
        }

        #endregion

        #region Text Sizes

        public static class TextSizes
        {
            public const int H1 = 36;
            public const int H2 = 28;
            public const int H3 = 20;
            public const int Body = 14;
            public const int Small = 12;
            public const int Tiny = 10;
        }

        #endregion

        #region Button Styles

        public enum ButtonStyle
        {
            Primary,
            Secondary,
            Outline,
            Ghost,
            Danger
        }

        public static Color GetButtonColor(ButtonStyle style)
        {
            return style switch
            {
                ButtonStyle.Primary => Colors.Primary,
                ButtonStyle.Secondary => Colors.Secondary,
                ButtonStyle.Outline => Color.clear,
                ButtonStyle.Ghost => Color.clear,
                ButtonStyle.Danger => Colors.Danger,
                _ => Colors.Primary
            };
        }

        public static Color GetButtonTextColor(ButtonStyle style)
        {
            return style switch
            {
                ButtonStyle.Primary => Colors.TextMain,
                ButtonStyle.Secondary => Colors.TextMain,
                ButtonStyle.Outline => Colors.TextSecondary,
                ButtonStyle.Ghost => Colors.TextMuted,
                ButtonStyle.Danger => Colors.TextMain,
                _ => Colors.TextMain
            };
        }

        #endregion

        #region Helpers

        public static Color HexToColor(string hex)
        {
            if (ColorUtility.TryParseHtmlString(hex, out Color color))
            {
                return color;
            }
            return Color.white;
        }

        public static Color WithAlpha(Color color, float alpha)
        {
            return new Color(color.r, color.g, color.b, alpha);
        }

        #endregion
    }

    /// <summary>
    /// 设计尺寸常量
    /// </summary>
    public static class DesignSize
    {
        public const int Width = 1280;
        public const int Height = 720;
    }
}
