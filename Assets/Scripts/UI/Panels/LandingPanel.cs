using UnityEngine;
using UnityEngine.UI;
using TMPro;
using CareerLife.Core;
using CareerLife.Services;

namespace CareerLife.UI.Panels
{
    /// <summary>
    /// Landing 场景控制器 - 对应 TypeScript 的 LandingScene.ts
    /// 游戏首页/着陆页
    /// </summary>
    public class LandingPanel : MonoBehaviour
    {
        [Header("Hero Section")]
        [SerializeField] private TextMeshProUGUI versionText;
        [SerializeField] private TextMeshProUGUI titleText1;
        [SerializeField] private TextMeshProUGUI titleText2;
        [SerializeField] private TextMeshProUGUI descriptionText;

        [Header("Buttons")]
        [SerializeField] private Button startButton;
        [SerializeField] private Button continueButton;
        [SerializeField] private Button newGameButton;

        [Header("Button Container")]
        [SerializeField] private GameObject singleButtonContainer;
        [SerializeField] private GameObject dualButtonContainer;

        [Header("Preview Card")]
        [SerializeField] private GameObject previewCard;
        [SerializeField] private TextMeshProUGUI statusText;

        [Header("Animation")]
        [SerializeField] private CanvasGroup heroGroup;
        [SerializeField] private CanvasGroup previewGroup;
        [SerializeField] private float animationDelay = 0.1f;

        [Header("Background Effects")]
        [SerializeField] private Image[] floatingOrbs;
        [SerializeField] private Image gradientGlow;

        private void Start()
        {
            Initialize();
            PlayEntranceAnimations();
        }

        private void Initialize()
        {
            // 设置文本
            if (versionText != null)
            {
                versionText.text = "Version 0.9 Beta";
            }

            if (titleText1 != null)
            {
                titleText1.text = "Simulate Reality.";
            }

            if (titleText2 != null)
            {
                titleText2.text = "Master the Workplace.";
            }

            if (descriptionText != null)
            {
                descriptionText.text = "职场人生 (Career Life) 是一款由 AI 驱动的职场模拟游戏。\n在动态、非线性的环境中体验求职、办公室政治与财富积累。";
            }

            // 检查存档状态
            bool hasSave = GameManager.Instance?.HasSaveData() ?? false;
            var resume = JobHuntSystem.Instance?.GetResume();
            bool hasCustomResume = resume != null && (resume.Name != "求职者" || hasSave);

            // 显示适当的按钮
            if (singleButtonContainer != null && dualButtonContainer != null)
            {
                if (hasCustomResume)
                {
                    singleButtonContainer.SetActive(false);
                    dualButtonContainer.SetActive(true);
                }
                else
                {
                    singleButtonContainer.SetActive(true);
                    dualButtonContainer.SetActive(false);
                }
            }

            // 绑定按钮事件
            if (startButton != null)
            {
                startButton.onClick.AddListener(OnStartClick);
            }

            if (continueButton != null)
            {
                continueButton.onClick.AddListener(OnContinueClick);
            }

            if (newGameButton != null)
            {
                newGameButton.onClick.AddListener(OnNewGameClick);
            }

            // 状态文本
            if (statusText != null)
            {
                statusText.text = "AI_ENGINE: ACTIVE";
            }

            // 启动背景动画
            StartBackgroundAnimations();
        }

        #region Button Handlers

        private void OnStartClick()
        {
            TransitionToScene(SceneNames.ResumeEdit);
        }

        private void OnContinueClick()
        {
            GameManager.Instance?.ContinueGame();
        }

        private void OnNewGameClick()
        {
            GameManager.Instance?.NewGame();
        }

        private void TransitionToScene(string sceneName)
        {
            if (SceneLoader.Instance != null)
            {
                SceneLoader.Instance.LoadScene(sceneName);
            }
            else
            {
                UnityEngine.SceneManagement.SceneManager.LoadScene(sceneName);
            }
        }

        #endregion

        #region Animations

        private void PlayEntranceAnimations()
        {
            // Hero 区域动画
            if (heroGroup != null)
            {
                heroGroup.alpha = 0;
                heroGroup.transform.localPosition += Vector3.down * 20;

                StartCoroutine(AnimateEntrance(heroGroup, 0f));
            }

            // Preview 卡片动画
            if (previewGroup != null)
            {
                previewGroup.alpha = 0;
                previewGroup.transform.localPosition += Vector3.down * 20;

                StartCoroutine(AnimateEntrance(previewGroup, 0.3f));
            }
        }

        private System.Collections.IEnumerator AnimateEntrance(CanvasGroup group, float delay)
        {
            yield return new WaitForSeconds(delay);

            float elapsed = 0f;
            float duration = 0.6f;
            Vector3 startPos = group.transform.localPosition;
            Vector3 endPos = startPos + Vector3.up * 20;

            while (elapsed < duration)
            {
                elapsed += Time.deltaTime;
                float t = elapsed / duration;
                t = 1 - Mathf.Pow(1 - t, 3);  // Ease out cubic

                group.alpha = t;
                group.transform.localPosition = Vector3.Lerp(startPos, endPos, t);

                yield return null;
            }

            group.alpha = 1;
            group.transform.localPosition = endPos;
        }

        private void StartBackgroundAnimations()
        {
            // 浮动光球动画
            if (floatingOrbs != null)
            {
                for (int i = 0; i < floatingOrbs.Length; i++)
                {
                    if (floatingOrbs[i] != null)
                    {
                        StartCoroutine(AnimateFloatingOrb(floatingOrbs[i], i));
                    }
                }
            }

            // 渐变光晕呼吸动画
            if (gradientGlow != null)
            {
                StartCoroutine(AnimateGlowBreathing());
            }
        }

        private System.Collections.IEnumerator AnimateFloatingOrb(Image orb, int index)
        {
            Vector3 startPos = orb.transform.localPosition;
            float duration = 5f + index * 0.6f;

            while (true)
            {
                float time = Time.time;
                float offsetX = Mathf.Sin(time / duration * Mathf.PI * 2) * 25;
                float offsetY = Mathf.Cos(time / duration * Mathf.PI * 2) * 15;

                orb.transform.localPosition = startPos + new Vector3(offsetX, offsetY, 0);

                yield return null;
            }
        }

        private System.Collections.IEnumerator AnimateGlowBreathing()
        {
            while (true)
            {
                float time = Time.time;
                float alpha = 0.7f + Mathf.Sin(time * 0.5f) * 0.3f;

                if (gradientGlow != null)
                {
                    var color = gradientGlow.color;
                    color.a = alpha;
                    gradientGlow.color = color;
                }

                yield return null;
            }
        }

        #endregion
    }
}
