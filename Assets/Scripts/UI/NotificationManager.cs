using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using CareerLife.Core;

namespace CareerLife.UI
{
    /// <summary>
    /// 通知管理器 - 右下角弹出通知
    /// </summary>
    public class NotificationManager : MonoBehaviour
    {
        public static NotificationManager Instance { get; private set; }

        [Header("Settings")]
        [SerializeField] private GameObject notificationPrefab;
        [SerializeField] private Transform notificationContainer;
        [SerializeField] private int maxNotifications = 5;
        [SerializeField] private float defaultDuration = 5f;

        private List<NotificationItem> _activeNotifications = new();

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

        private void Start()
        {
            // 订阅全局通知事件
            GameEvents.OnNotification += Show;
        }

        private void OnDestroy()
        {
            GameEvents.OnNotification -= Show;
        }

        #region Public Methods

        public void Success(string title, string message, float duration = 0)
        {
            Show("success", $"{title}\n{message}", duration > 0 ? duration : defaultDuration);
        }

        public void Error(string title, string message, float duration = 0)
        {
            Show("error", $"{title}\n{message}", duration > 0 ? duration : defaultDuration);
        }

        public void Warning(string title, string message, float duration = 0)
        {
            Show("warning", $"{title}\n{message}", duration > 0 ? duration : defaultDuration);
        }

        public void Info(string title, string message, float duration = 0)
        {
            Show("info", $"{title}\n{message}", duration > 0 ? duration : defaultDuration);
        }

        public void Show(string type, string message, float duration)
        {
            // 限制最大数量
            while (_activeNotifications.Count >= maxNotifications)
            {
                var oldest = _activeNotifications[0];
                _activeNotifications.RemoveAt(0);
                if (oldest != null && oldest.gameObject != null)
                {
                    Destroy(oldest.gameObject);
                }
            }

            // 创建通知
            if (notificationPrefab == null || notificationContainer == null)
            {
                Debug.LogWarning("[NotificationManager] Prefab or container not set. Using fallback log.");
                Debug.Log($"[Notification] [{type}] {message}");
                return;
            }

            var go = Instantiate(notificationPrefab, notificationContainer);
            var item = go.GetComponent<NotificationItem>();

            if (item != null)
            {
                item.Initialize(type, message, duration, OnNotificationDismissed);
                _activeNotifications.Add(item);
            }
        }

        #endregion

        private void OnNotificationDismissed(NotificationItem item)
        {
            _activeNotifications.Remove(item);
        }
    }

    /// <summary>
    /// 单个通知项
    /// </summary>
    public class NotificationItem : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private Image background;
        [SerializeField] private Image iconImage;
        [SerializeField] private TextMeshProUGUI titleText;
        [SerializeField] private TextMeshProUGUI messageText;
        [SerializeField] private Button closeButton;
        [SerializeField] private CanvasGroup canvasGroup;

        private float _duration;
        private float _timer;
        private bool _isDismissing;
        private System.Action<NotificationItem> _onDismissed;

        public void Initialize(string type, string message, float duration, System.Action<NotificationItem> onDismissed)
        {
            _duration = duration;
            _onDismissed = onDismissed;

            // 解析消息
            string[] parts = message.Split('\n');
            if (titleText != null)
            {
                titleText.text = parts.Length > 0 ? parts[0] : "";
            }
            if (messageText != null)
            {
                messageText.text = parts.Length > 1 ? parts[1] : "";
            }

            // 设置颜色
            Color color = type switch
            {
                "success" => UIConfig.Colors.Success,
                "error" => UIConfig.Colors.Danger,
                "warning" => UIConfig.Colors.Warning,
                _ => UIConfig.Colors.Primary
            };

            if (background != null)
            {
                background.color = UIConfig.WithAlpha(color, 0.2f);
            }
            if (iconImage != null)
            {
                iconImage.color = color;
            }

            // 关闭按钮
            if (closeButton != null)
            {
                closeButton.onClick.AddListener(Dismiss);
            }

            // 入场动画
            if (canvasGroup != null)
            {
                canvasGroup.alpha = 0;
                StartCoroutine(FadeIn());
            }
        }

        private void Update()
        {
            if (_isDismissing) return;

            _timer += Time.deltaTime;
            if (_timer >= _duration)
            {
                Dismiss();
            }
        }

        public void Dismiss()
        {
            if (_isDismissing) return;
            _isDismissing = true;

            StartCoroutine(FadeOut());
        }

        private System.Collections.IEnumerator FadeIn()
        {
            float elapsed = 0f;
            float duration = 0.3f;
            Vector3 startPos = transform.localPosition + Vector3.right * 100;
            Vector3 endPos = transform.localPosition;

            while (elapsed < duration)
            {
                elapsed += Time.deltaTime;
                float t = elapsed / duration;
                t = 1 - (1 - t) * (1 - t);  // Ease out

                if (canvasGroup != null)
                {
                    canvasGroup.alpha = t;
                }
                transform.localPosition = Vector3.Lerp(startPos, endPos, t);

                yield return null;
            }

            if (canvasGroup != null)
            {
                canvasGroup.alpha = 1;
            }
            transform.localPosition = endPos;
        }

        private System.Collections.IEnumerator FadeOut()
        {
            float elapsed = 0f;
            float duration = 0.2f;
            Vector3 startPos = transform.localPosition;
            Vector3 endPos = transform.localPosition + Vector3.right * 50;

            while (elapsed < duration)
            {
                elapsed += Time.deltaTime;
                float t = elapsed / duration;

                if (canvasGroup != null)
                {
                    canvasGroup.alpha = 1 - t;
                }
                transform.localPosition = Vector3.Lerp(startPos, endPos, t);

                yield return null;
            }

            _onDismissed?.Invoke(this);
            Destroy(gameObject);
        }
    }
}
