using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using TMPro;

namespace CareerLife.UI.Common
{
    /// <summary>
    /// 现代风格按钮 - 对应 TypeScript 的 createStyledButton
    /// </summary>
    [RequireComponent(typeof(Button))]
    public class StyledButton : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler, IPointerDownHandler, IPointerUpHandler
    {
        [Header("Style")]
        [SerializeField] private UIConfig.ButtonStyle style = UIConfig.ButtonStyle.Primary;

        [Header("References")]
        [SerializeField] private Image background;
        [SerializeField] private TextMeshProUGUI label;
        [SerializeField] private Image border;

        [Header("Animation")]
        [SerializeField] private float hoverScale = 1.02f;
        [SerializeField] private float pressScale = 0.98f;
        [SerializeField] private float animDuration = 0.1f;

        private Button _button;
        private Color _normalColor;
        private Color _hoverColor;
        private Vector3 _originalScale;

        private void Awake()
        {
            _button = GetComponent<Button>();
            _originalScale = transform.localScale;
            ApplyStyle();
        }

        public void SetStyle(UIConfig.ButtonStyle newStyle)
        {
            style = newStyle;
            ApplyStyle();
        }

        public void SetLabel(string text)
        {
            if (label != null)
            {
                label.text = text;
            }
        }

        private void ApplyStyle()
        {
            _normalColor = UIConfig.GetButtonColor(style);
            _hoverColor = Color.Lerp(_normalColor, Color.white, 0.15f);

            if (background != null)
            {
                if (style == UIConfig.ButtonStyle.Outline || style == UIConfig.ButtonStyle.Ghost)
                {
                    background.color = Color.clear;
                }
                else
                {
                    background.color = _normalColor;
                }
            }

            if (label != null)
            {
                label.color = UIConfig.GetButtonTextColor(style);
            }

            if (border != null)
            {
                if (style == UIConfig.ButtonStyle.Outline)
                {
                    border.gameObject.SetActive(true);
                    border.color = UIConfig.Colors.BorderMedium;
                }
                else
                {
                    border.gameObject.SetActive(false);
                }
            }
        }

        public void OnPointerEnter(PointerEventData eventData)
        {
            if (!_button.interactable) return;

            StopAllCoroutines();
            StartCoroutine(AnimateScale(hoverScale));

            if (background != null && style != UIConfig.ButtonStyle.Outline && style != UIConfig.ButtonStyle.Ghost)
            {
                background.color = _hoverColor;
            }

            if (border != null && style == UIConfig.ButtonStyle.Outline)
            {
                border.color = UIConfig.Colors.Primary;
            }
        }

        public void OnPointerExit(PointerEventData eventData)
        {
            if (!_button.interactable) return;

            StopAllCoroutines();
            StartCoroutine(AnimateScale(1f));

            if (background != null && style != UIConfig.ButtonStyle.Outline && style != UIConfig.ButtonStyle.Ghost)
            {
                background.color = _normalColor;
            }

            if (border != null && style == UIConfig.ButtonStyle.Outline)
            {
                border.color = UIConfig.Colors.BorderMedium;
            }
        }

        public void OnPointerDown(PointerEventData eventData)
        {
            if (!_button.interactable) return;

            StopAllCoroutines();
            StartCoroutine(AnimateScale(pressScale));
        }

        public void OnPointerUp(PointerEventData eventData)
        {
            if (!_button.interactable) return;

            StopAllCoroutines();
            StartCoroutine(AnimateScale(hoverScale));
        }

        private System.Collections.IEnumerator AnimateScale(float targetScale)
        {
            Vector3 start = transform.localScale;
            Vector3 end = _originalScale * targetScale;
            float elapsed = 0f;

            while (elapsed < animDuration)
            {
                elapsed += Time.unscaledDeltaTime;
                float t = elapsed / animDuration;
                t = 1 - (1 - t) * (1 - t);  // Ease out

                transform.localScale = Vector3.Lerp(start, end, t);
                yield return null;
            }

            transform.localScale = end;
        }
    }

    /// <summary>
    /// 毛玻璃面板效果
    /// </summary>
    public class GlassPanel : MonoBehaviour
    {
        [Header("Settings")]
        [SerializeField] private float alpha = 0.8f;
        [SerializeField] private bool hasBorder = true;
        [SerializeField] private float borderAlpha = 0.1f;

        [Header("References")]
        [SerializeField] private Image background;
        [SerializeField] private Image border;

        private void Start()
        {
            ApplyEffect();
        }

        public void ApplyEffect()
        {
            if (background != null)
            {
                background.color = UIConfig.WithAlpha(UIConfig.Colors.Panel, alpha);
            }

            if (border != null)
            {
                if (hasBorder)
                {
                    border.gameObject.SetActive(true);
                    border.color = UIConfig.WithAlpha(Color.white, borderAlpha);
                }
                else
                {
                    border.gameObject.SetActive(false);
                }
            }
        }
    }

    /// <summary>
    /// 进度条
    /// </summary>
    public class ProgressBar : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private Image fillImage;
        [SerializeField] private Image backgroundImage;
        [SerializeField] private TextMeshProUGUI valueText;
        [SerializeField] private TextMeshProUGUI labelText;

        [Header("Settings")]
        [SerializeField] private Color fillColor = UIConfig.Colors.Primary;
        [SerializeField] private bool showPercentage = true;

        private float _value;

        public float Value
        {
            get => _value;
            set => SetValue(value);
        }

        public void SetValue(float value)
        {
            _value = Mathf.Clamp01(value);

            if (fillImage != null)
            {
                fillImage.fillAmount = _value;
            }

            if (valueText != null && showPercentage)
            {
                valueText.text = $"{Mathf.RoundToInt(_value * 100)}%";
            }
        }

        public void SetLabel(string label)
        {
            if (labelText != null)
            {
                labelText.text = label;
            }
        }

        public void SetColor(Color color)
        {
            fillColor = color;
            if (fillImage != null)
            {
                fillImage.color = fillColor;
            }
        }
    }

    /// <summary>
    /// 标签页切换器
    /// </summary>
    public class TabSwitcher : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private Button[] tabButtons;
        [SerializeField] private GameObject[] tabPanels;

        [Header("Style")]
        [SerializeField] private Color activeColor = UIConfig.Colors.Primary;
        [SerializeField] private Color inactiveColor = UIConfig.Colors.TextMuted;

        private int _currentTab;

        private void Start()
        {
            for (int i = 0; i < tabButtons.Length; i++)
            {
                int index = i;
                tabButtons[i].onClick.AddListener(() => SwitchToTab(index));
            }

            SwitchToTab(0);
        }

        public void SwitchToTab(int index)
        {
            _currentTab = index;

            for (int i = 0; i < tabPanels.Length; i++)
            {
                if (tabPanels[i] != null)
                {
                    tabPanels[i].SetActive(i == index);
                }
            }

            for (int i = 0; i < tabButtons.Length; i++)
            {
                var text = tabButtons[i].GetComponentInChildren<TextMeshProUGUI>();
                if (text != null)
                {
                    text.color = i == index ? activeColor : inactiveColor;
                }

                var bg = tabButtons[i].GetComponent<Image>();
                if (bg != null)
                {
                    bg.color = i == index
                        ? UIConfig.WithAlpha(activeColor, 0.2f)
                        : Color.clear;
                }
            }
        }

        public int CurrentTab => _currentTab;
    }
}
