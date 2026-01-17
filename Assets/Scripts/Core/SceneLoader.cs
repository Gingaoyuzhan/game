using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using System.Collections;

namespace CareerLife.Core
{
    /// <summary>
    /// 场景加载器 - 带过渡动画
    /// </summary>
    public class SceneLoader : MonoBehaviour
    {
        public static SceneLoader Instance { get; private set; }

        [Header("Transition Settings")]
        [SerializeField] private CanvasGroup fadeCanvasGroup;
        [SerializeField] private float fadeDuration = 0.4f;

        [Header("Loading Screen")]
        [SerializeField] private GameObject loadingScreen;
        [SerializeField] private Slider progressBar;
        [SerializeField] private TMPro.TextMeshProUGUI progressText;

        private bool _isTransitioning;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;
            DontDestroyOnLoad(gameObject);

            if (fadeCanvasGroup != null)
            {
                fadeCanvasGroup.alpha = 0;
                fadeCanvasGroup.blocksRaycasts = false;
            }

            if (loadingScreen != null)
            {
                loadingScreen.SetActive(false);
            }
        }

        /// <summary>
        /// 加载场景（带淡入淡出）
        /// </summary>
        public void LoadScene(string sceneName, bool showProgress = false)
        {
            if (_isTransitioning) return;
            StartCoroutine(TransitionToScene(sceneName, showProgress));
        }

        /// <summary>
        /// 重新加载当前场景
        /// </summary>
        public void ReloadCurrentScene()
        {
            LoadScene(SceneManager.GetActiveScene().name);
        }

        private IEnumerator TransitionToScene(string sceneName, bool showProgress)
        {
            _isTransitioning = true;

            // 淡出
            yield return StartCoroutine(Fade(1f));

            // 显示加载界面
            if (showProgress && loadingScreen != null)
            {
                loadingScreen.SetActive(true);
                if (progressBar != null) progressBar.value = 0;
                if (progressText != null) progressText.text = "0%";
            }

            // 异步加载场景
            var operation = SceneManager.LoadSceneAsync(sceneName);
            operation.allowSceneActivation = false;

            while (operation.progress < 0.9f)
            {
                float progress = Mathf.Clamp01(operation.progress / 0.9f);

                if (showProgress)
                {
                    if (progressBar != null) progressBar.value = progress;
                    if (progressText != null) progressText.text = $"{Mathf.RoundToInt(progress * 100)}%";
                }

                yield return null;
            }

            // 完成加载
            if (showProgress)
            {
                if (progressBar != null) progressBar.value = 1f;
                if (progressText != null) progressText.text = "100%";
                yield return new WaitForSeconds(0.2f);
            }

            operation.allowSceneActivation = true;

            // 等待场景激活
            yield return new WaitUntil(() => operation.isDone);

            // 隐藏加载界面
            if (loadingScreen != null)
            {
                loadingScreen.SetActive(false);
            }

            // 淡入
            yield return StartCoroutine(Fade(0f));

            _isTransitioning = false;
        }

        private IEnumerator Fade(float targetAlpha)
        {
            if (fadeCanvasGroup == null) yield break;

            fadeCanvasGroup.blocksRaycasts = targetAlpha > 0;

            float startAlpha = fadeCanvasGroup.alpha;
            float elapsed = 0f;

            while (elapsed < fadeDuration)
            {
                elapsed += Time.unscaledDeltaTime;
                fadeCanvasGroup.alpha = Mathf.Lerp(startAlpha, targetAlpha, elapsed / fadeDuration);
                yield return null;
            }

            fadeCanvasGroup.alpha = targetAlpha;
        }

        /// <summary>
        /// 快速切换场景（无动画）
        /// </summary>
        public void LoadSceneImmediate(string sceneName)
        {
            SceneManager.LoadScene(sceneName);
        }
    }

    /// <summary>
    /// 场景名称常量
    /// </summary>
    public static class SceneNames
    {
        public const string Landing = "Landing";
        public const string ResumeEdit = "ResumeEdit";
        public const string JobHunt = "JobHunt";
        public const string Interview = "Interview";
        public const string Office = "Office";
        public const string Stock = "Stock";
        public const string GameOver = "GameOver";
    }
}
