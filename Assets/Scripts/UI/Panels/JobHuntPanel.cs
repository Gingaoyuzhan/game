using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using CareerLife.Core;
using CareerLife.Data;
using CareerLife.Services;
using CareerLife.UI.Common;

namespace CareerLife.UI.Panels
{
    /// <summary>
    /// 求职场景控制器 - 对应 TypeScript 的 JobHuntScene.ts
    /// </summary>
    public class JobHuntPanel : MonoBehaviour
    {
        [Header("Status Bar")]
        [SerializeField] private TextMeshProUGUI savingsText;
        [SerializeField] private ProgressBar stressBar;
        [SerializeField] private ProgressBar confidenceBar;
        [SerializeField] private TextMeshProUGUI dayText;
        [SerializeField] private TextMeshProUGUI applyCountText;
        [SerializeField] private TextMeshProUGUI interviewCountText;
        [SerializeField] private TextMeshProUGUI offerCountText;
        [SerializeField] private Button nextDayButton;

        [Header("Navigation")]
        [SerializeField] private Button jobsNavButton;
        [SerializeField] private Button applicationsNavButton;
        [SerializeField] private Button interviewsNavButton;
        [SerializeField] private Button offersNavButton;
        [SerializeField] private Button resumeButton;
        [SerializeField] private Button stockButton;
        [SerializeField] private Button officeButton;

        [Header("Content Panels")]
        [SerializeField] private GameObject jobsPanel;
        [SerializeField] private GameObject applicationsPanel;
        [SerializeField] private GameObject interviewsPanel;
        [SerializeField] private GameObject offersPanel;

        [Header("Jobs Panel")]
        [SerializeField] private Transform jobListContainer;
        [SerializeField] private GameObject jobCardPrefab;
        [SerializeField] private TextMeshProUGUI pageText;
        [SerializeField] private Button prevPageButton;
        [SerializeField] private Button nextPageButton;

        [Header("Detail Dialog")]
        [SerializeField] private GameObject detailDialog;
        [SerializeField] private CanvasGroup dialogOverlay;

        private enum Tab { Jobs, Applications, Interviews, Offers }
        private Tab _currentTab = Tab.Jobs;
        private int _currentPage = 0;
        private const int ItemsPerPage = 4;

        private void Start()
        {
            Initialize();
            BindEvents();
            RefreshContent();
        }

        private void OnDestroy()
        {
            UnbindEvents();
        }

        private void Initialize()
        {
            // 初始化动态职位
            JobHuntSystem.Instance?.InitializeDynamicJobs(() =>
            {
                if (_currentTab == Tab.Jobs)
                {
                    RefreshContent();
                }
            });

            // 绑定导航按钮
            jobsNavButton?.onClick.AddListener(() => SwitchTab(Tab.Jobs));
            applicationsNavButton?.onClick.AddListener(() => SwitchTab(Tab.Applications));
            interviewsNavButton?.onClick.AddListener(() => SwitchTab(Tab.Interviews));
            offersNavButton?.onClick.AddListener(() => SwitchTab(Tab.Offers));

            // 绑定功能按钮
            resumeButton?.onClick.AddListener(OnResumeClick);
            stockButton?.onClick.AddListener(OnStockClick);
            officeButton?.onClick.AddListener(OnOfficeClick);
            nextDayButton?.onClick.AddListener(OnNextDayClick);

            // 分页按钮
            prevPageButton?.onClick.AddListener(OnPrevPage);
            nextPageButton?.onClick.AddListener(OnNextPage);

            // 隐藏详情对话框
            if (detailDialog != null)
            {
                detailDialog.SetActive(false);
            }
        }

        private void BindEvents()
        {
            JobHuntSystem.Instance?.OnEvent(OnJobHuntEvent);
            GameEvents.OnJobsUpdated += RefreshContent;
        }

        private void UnbindEvents()
        {
            JobHuntSystem.Instance?.OffEvent(OnJobHuntEvent);
            GameEvents.OnJobsUpdated -= RefreshContent;
        }

        private void OnJobHuntEvent(string eventName, object data)
        {
            if (eventName == "jobs_updated" && _currentTab == Tab.Jobs)
            {
                RefreshContent();
            }
        }

        #region Navigation

        private void SwitchTab(Tab tab)
        {
            _currentTab = tab;
            _currentPage = 0;

            // 更新面板显示
            if (jobsPanel != null) jobsPanel.SetActive(tab == Tab.Jobs);
            if (applicationsPanel != null) applicationsPanel.SetActive(tab == Tab.Applications);
            if (interviewsPanel != null) interviewsPanel.SetActive(tab == Tab.Interviews);
            if (offersPanel != null) offersPanel.SetActive(tab == Tab.Offers);

            // 更新导航按钮样式
            UpdateNavStyles();

            RefreshContent();
        }

        private void UpdateNavStyles()
        {
            UpdateNavButton(jobsNavButton, _currentTab == Tab.Jobs);
            UpdateNavButton(applicationsNavButton, _currentTab == Tab.Applications);
            UpdateNavButton(interviewsNavButton, _currentTab == Tab.Interviews);
            UpdateNavButton(offersNavButton, _currentTab == Tab.Offers);
        }

        private void UpdateNavButton(Button button, bool isActive)
        {
            if (button == null) return;

            var text = button.GetComponentInChildren<TextMeshProUGUI>();
            if (text != null)
            {
                text.color = isActive ? UIConfig.Colors.TextMain : UIConfig.Colors.TextMuted;
                text.fontStyle = isActive ? FontStyles.Bold : FontStyles.Normal;
            }

            var bg = button.GetComponent<Image>();
            if (bg != null)
            {
                bg.color = isActive
                    ? UIConfig.WithAlpha(UIConfig.Colors.Primary, 0.2f)
                    : Color.clear;
            }
        }

        #endregion

        #region Content Refresh

        private void RefreshContent()
        {
            UpdateStatusBar();

            switch (_currentTab)
            {
                case Tab.Jobs:
                    RefreshJobList();
                    break;
                case Tab.Applications:
                    RefreshApplications();
                    break;
                case Tab.Interviews:
                    RefreshInterviews();
                    break;
                case Tab.Offers:
                    RefreshOffers();
                    break;
            }
        }

        private void UpdateStatusBar()
        {
            var status = JobHuntSystem.Instance?.GetStatus();
            if (status == null) return;

            if (savingsText != null)
            {
                savingsText.text = $"¥{status.Savings:N0}";
                savingsText.color = status.Savings < 5000 ? UIConfig.Colors.Danger : UIConfig.Colors.Success;
            }

            if (stressBar != null)
            {
                stressBar.SetValue(status.Anxiety / 100f);
                stressBar.SetColor(status.Anxiety >= 70 ? UIConfig.Colors.Danger : UIConfig.Colors.Warning);
            }

            if (confidenceBar != null)
            {
                confidenceBar.SetValue(status.Confidence / 100f);
                confidenceBar.SetColor(UIConfig.Colors.Success);
            }

            if (dayText != null)
            {
                dayText.text = $"DAY {status.CurrentDay}";
            }

            if (applyCountText != null) applyCountText.text = status.TotalApplications.ToString();
            if (interviewCountText != null) interviewCountText.text = status.TotalInterviews.ToString();
            if (offerCountText != null) offerCountText.text = status.TotalOffers.ToString();
        }

        private void RefreshJobList()
        {
            if (jobListContainer == null || jobCardPrefab == null) return;

            // 清除现有卡片
            foreach (Transform child in jobListContainer)
            {
                Destroy(child.gameObject);
            }

            var jobs = JobHuntSystem.Instance?.GetJobPositions() ?? new List<JobPosition>();
            var companies = JobHuntSystem.Instance?.GetCompanies() ?? new List<Company>();

            int totalPages = Mathf.CeilToInt((float)jobs.Count / ItemsPerPage);
            int startIdx = _currentPage * ItemsPerPage;
            int endIdx = Mathf.Min(startIdx + ItemsPerPage, jobs.Count);

            for (int i = startIdx; i < endIdx; i++)
            {
                var job = jobs[i];
                var company = companies.Find(c => c.Id == job.CompanyId);
                if (company == null) continue;

                var cardGO = Instantiate(jobCardPrefab, jobListContainer);
                var card = cardGO.GetComponent<JobCardItem>();
                if (card != null)
                {
                    card.Initialize(job, company, OnJobCardClick, OnApplyClick);
                }
            }

            // 更新分页
            if (pageText != null)
            {
                pageText.text = $"第 {_currentPage + 1} / {Mathf.Max(1, totalPages)} 页";
            }

            if (prevPageButton != null) prevPageButton.interactable = _currentPage > 0;
            if (nextPageButton != null) nextPageButton.interactable = _currentPage < totalPages - 1;
        }

        private void RefreshApplications()
        {
            // TODO: 实现申请列表刷新
            Debug.Log("[JobHuntPanel] Refresh applications");
        }

        private void RefreshInterviews()
        {
            // TODO: 实现面试列表刷新
            Debug.Log("[JobHuntPanel] Refresh interviews");
        }

        private void RefreshOffers()
        {
            // TODO: 实现 Offer 列表刷新
            Debug.Log("[JobHuntPanel] Refresh offers");
        }

        #endregion

        #region Handlers

        private void OnJobCardClick(JobPosition job, Company company)
        {
            ShowJobDetail(job, company);
        }

        private void OnApplyClick(JobPosition job)
        {
            var result = JobHuntSystem.Instance?.ApplyJob(job.Id);
            if (result?.success == true)
            {
                NotificationManager.Instance?.Success("简历投递成功", $"您的简历已投递至 {job.Title}");
                RefreshContent();
            }
            else
            {
                NotificationManager.Instance?.Warning("投递失败", result?.message ?? "未知错误");
            }
        }

        private void ShowJobDetail(JobPosition job, Company company)
        {
            // TODO: 显示职位详情对话框
            Debug.Log($"[JobHuntPanel] Show detail for {job.Title} at {company.Name}");
        }

        private void OnPrevPage()
        {
            if (_currentPage > 0)
            {
                _currentPage--;
                RefreshContent();
            }
        }

        private void OnNextPage()
        {
            var jobs = JobHuntSystem.Instance?.GetJobPositions() ?? new List<JobPosition>();
            int totalPages = Mathf.CeilToInt((float)jobs.Count / ItemsPerPage);

            if (_currentPage < totalPages - 1)
            {
                _currentPage++;
                RefreshContent();

                // 预加载更多职位
                if (_currentPage >= totalPages - 2)
                {
                    JobHuntSystem.Instance?.FetchMoreJobs();
                }
            }
        }

        private void OnResumeClick()
        {
            SceneLoader.Instance?.LoadScene(SceneNames.ResumeEdit);
        }

        private void OnStockClick()
        {
            SceneLoader.Instance?.LoadScene(SceneNames.Stock);
        }

        private void OnOfficeClick()
        {
            SceneLoader.Instance?.LoadScene(SceneNames.Office);
        }

        private void OnNextDayClick()
        {
            var result = JobHuntSystem.Instance?.AdvanceDay();
            if (result == null) return;

            // 处理事件
            foreach (var evt in result.Events)
            {
                switch (evt.Type)
                {
                    case "application_viewed":
                        NotificationManager.Instance?.Info("简历被查看", $"{evt.Data?.Company?.Name} 查看了您的简历");
                        break;
                    case "interview_invited":
                        NotificationManager.Instance?.Success("面试邀请", $"恭喜！{evt.Data?.Company?.Name} 邀请您参加面试");
                        break;
                    case "application_rejected":
                        NotificationManager.Instance?.Error("申请被拒", $"{evt.Data?.Company?.Name}: {evt.Data?.Reason}");
                        break;
                    case "offer_received":
                        NotificationManager.Instance?.Success("收到 Offer!", $"{evt.Data?.Company?.Name} 向您发放了 Offer");
                        break;
                    case "bankrupt":
                        // 跳转到游戏结束
                        Invoke(nameof(GoToGameOver), 2f);
                        break;
                    case "timeout":
                        Invoke(nameof(GoToGameOver), 2f);
                        break;
                }
            }

            NotificationManager.Instance?.Info("新的一天", $"第 {result.NewDay} 天开始了");
            RefreshContent();
        }

        private void GoToGameOver()
        {
            SceneLoader.Instance?.LoadScene(SceneNames.GameOver);
        }

        #endregion
    }

    /// <summary>
    /// 职位卡片项
    /// </summary>
    public class JobCardItem : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private TextMeshProUGUI companyText;
        [SerializeField] private TextMeshProUGUI titleText;
        [SerializeField] private TextMeshProUGUI salaryText;
        [SerializeField] private TextMeshProUGUI requirementsText;
        [SerializeField] private Image companyTypeIndicator;
        [SerializeField] private Button cardButton;
        [SerializeField] private Button applyButton;
        [SerializeField] private TextMeshProUGUI applyButtonText;

        private JobPosition _job;
        private Company _company;
        private System.Action<JobPosition, Company> _onCardClick;
        private System.Action<JobPosition> _onApplyClick;

        public void Initialize(
            JobPosition job,
            Company company,
            System.Action<JobPosition, Company> onCardClick,
            System.Action<JobPosition> onApplyClick)
        {
            _job = job;
            _company = company;
            _onCardClick = onCardClick;
            _onApplyClick = onApplyClick;

            // 设置文本
            if (companyText != null) companyText.text = company.Name.ToUpper();
            if (titleText != null) titleText.text = job.Title;
            if (salaryText != null)
            {
                salaryText.text = $"¥{job.SalaryRange[0] / 1000}k - {job.SalaryRange[1] / 1000}k";
            }
            if (requirementsText != null)
            {
                requirementsText.text = $"{job.Experience}  •  {job.Education}";
            }

            // 公司类型颜色
            if (companyTypeIndicator != null)
            {
                companyTypeIndicator.color = company.Type switch
                {
                    "large" => UIConfig.Colors.Primary,
                    "foreign" => UIConfig.Colors.Accent,
                    "startup" => UIConfig.Colors.Warning,
                    "state" => UIConfig.Colors.Danger,
                    _ => UIConfig.Colors.TextSecondary
                };
            }

            // 检查是否已投递
            var applications = JobHuntSystem.Instance?.GetApplications();
            bool hasApplied = applications?.Exists(a => a.JobId == job.Id) ?? false;

            if (applyButton != null)
            {
                applyButton.interactable = !hasApplied;
                if (applyButtonText != null)
                {
                    applyButtonText.text = hasApplied ? "✓ 已投递" : "投递简历";
                }
            }

            // 绑定事件
            cardButton?.onClick.AddListener(() => _onCardClick?.Invoke(_job, _company));
            applyButton?.onClick.AddListener(() =>
            {
                if (!hasApplied)
                {
                    _onApplyClick?.Invoke(_job);
                }
            });
        }
    }
}
