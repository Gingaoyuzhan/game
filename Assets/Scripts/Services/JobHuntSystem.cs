using System;
using System.Collections.Generic;
using UnityEngine;
using CareerLife.Core;
using CareerLife.Data;

namespace CareerLife.Services
{
    /// <summary>
    /// 求职系统 - 对应 TypeScript 的 JobHuntSystem.ts
    /// 管理求职流程：简历、职位、投递、面试、Offer
    /// </summary>
    public class JobHuntSystem : MonoBehaviour
    {
        public static JobHuntSystem Instance { get; private set; }

        // 数据
        private Resume _resume;
        private JobHuntStatus _status;
        private List<Company> _companies = new();
        private List<JobPosition> _jobs = new();
        private List<Application> _applications = new();

        // 事件
        private List<Action<string, object>> _eventListeners = new();

        // 状态
        private bool _isFetching;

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
            _resume = new Resume();
            _status = new JobHuntStatus();
            _companies.Clear();
            _jobs.Clear();
            _applications.Clear();

            // 生成初始公司和职位
            GenerateInitialData();
        }

        private void GenerateInitialData()
        {
            // 生成一些初始公司
            _companies = new List<Company>
            {
                new Company
                {
                    Id = "comp_001",
                    Name = "字节跳动",
                    Type = "large",
                    Industry = "互联网",
                    Size = "1000人以上",
                    Reputation = 5,
                    InterviewDifficulty = 5,
                    WorkLifeBalance = 2,
                    Description = "全球领先的科技公司，以创新驱动增长"
                },
                new Company
                {
                    Id = "comp_002",
                    Name = "阿里巴巴",
                    Type = "large",
                    Industry = "电商/云计算",
                    Size = "1000人以上",
                    Reputation = 5,
                    InterviewDifficulty = 5,
                    WorkLifeBalance = 2,
                    Description = "让天下没有难做的生意"
                },
                new Company
                {
                    Id = "comp_003",
                    Name = "微软中国",
                    Type = "foreign",
                    Industry = "软件/云服务",
                    Size = "1000人以上",
                    Reputation = 5,
                    InterviewDifficulty = 4,
                    WorkLifeBalance = 4,
                    Description = "予力全球每一人、每一组织，成就不凡"
                },
                new Company
                {
                    Id = "comp_004",
                    Name = "创新科技",
                    Type = "startup",
                    Industry = "AI/机器学习",
                    Size = "50-200人",
                    Reputation = 3,
                    InterviewDifficulty = 3,
                    WorkLifeBalance = 3,
                    Description = "专注人工智能领域的创业公司"
                },
                new Company
                {
                    Id = "comp_005",
                    Name = "国有软件",
                    Type = "state",
                    Industry = "信息技术",
                    Size = "500-1000人",
                    Reputation = 3,
                    InterviewDifficulty = 2,
                    WorkLifeBalance = 4,
                    Description = "国有大型软件企业"
                }
            };

            // 生成初始职位
            _jobs = new List<JobPosition>
            {
                new JobPosition
                {
                    Id = "job_001",
                    CompanyId = "comp_001",
                    Title = "前端开发工程师",
                    Department = "产品研发",
                    SalaryRange = new[] { 25000, 40000 },
                    Experience = "1-3年",
                    Education = "本科",
                    Requirements = new List<string> { "熟悉 React/Vue", "良好的沟通能力", "有大型项目经验优先" },
                    Benefits = new List<string> { "六险一金", "免费三餐", "年终奖" },
                    Urgency = "normal",
                    MatchScore = 75
                },
                new JobPosition
                {
                    Id = "job_002",
                    CompanyId = "comp_002",
                    Title = "Java 开发工程师",
                    Department = "技术部",
                    SalaryRange = new[] { 20000, 35000 },
                    Experience = "3-5年",
                    Education = "本科",
                    Requirements = new List<string> { "精通 Java", "熟悉 Spring 框架", "有分布式系统经验" },
                    Benefits = new List<string> { "五险一金", "股票期权", "年终奖" },
                    Urgency = "urgent",
                    MatchScore = 60
                },
                new JobPosition
                {
                    Id = "job_003",
                    CompanyId = "comp_003",
                    Title = "软件工程师",
                    Department = "Azure 云服务",
                    SalaryRange = new[] { 30000, 50000 },
                    Experience = "3-5年",
                    Education = "硕士",
                    Requirements = new List<string> { "熟悉云计算", "良好的英语能力", "有开源项目经验优先" },
                    Benefits = new List<string> { "六险一金", "弹性工作", "国际化团队" },
                    Urgency = "normal",
                    MatchScore = 50
                },
                new JobPosition
                {
                    Id = "job_004",
                    CompanyId = "comp_004",
                    Title = "AI 算法实习生",
                    Department = "算法组",
                    SalaryRange = new[] { 8000, 12000 },
                    Experience = "不限",
                    Education = "本科",
                    Requirements = new List<string> { "了解机器学习基础", "熟悉 Python", "有学习热情" },
                    Benefits = new List<string> { "转正机会", "导师指导", "弹性工作" },
                    Urgency = "asap",
                    MatchScore = 85
                },
                new JobPosition
                {
                    Id = "job_005",
                    CompanyId = "comp_005",
                    Title = "软件开发工程师",
                    Department = "研发中心",
                    SalaryRange = new[] { 15000, 25000 },
                    Experience = "1-3年",
                    Education = "本科",
                    Requirements = new List<string> { "熟悉 Java 或 C++", "有团队协作精神", "能适应加班" },
                    Benefits = new List<string> { "五险一金", "稳定性高", "国企福利" },
                    Urgency = "normal",
                    MatchScore = 70
                }
            };

            Debug.Log($"[JobHuntSystem] Initialized with {_companies.Count} companies and {_jobs.Count} jobs.");
        }

        #region Resume

        public Resume GetResume() => _resume;

        public void SetResume(Resume resume)
        {
            _resume = resume;
        }

        public void UpdateResume(Resume resume)
        {
            _resume = resume;
            // 重新计算职位匹配度
            foreach (var job in _jobs)
            {
                job.MatchScore = CalculateMatchScore(job);
            }
        }

        private int CalculateMatchScore(JobPosition job)
        {
            int score = 50;  // 基础分

            // 学历匹配
            var eduLevel = new Dictionary<string, int>
            {
                ["high_school"] = 1, ["college"] = 2, ["bachelor"] = 3, ["master"] = 4, ["phd"] = 5
            };

            var jobEduLevel = new Dictionary<string, int>
            {
                ["不限"] = 0, ["大专"] = 2, ["本科"] = 3, ["硕士"] = 4, ["博士"] = 5
            };

            if (eduLevel.TryGetValue(_resume.Education, out int myEdu) &&
                jobEduLevel.TryGetValue(job.Education, out int reqEdu))
            {
                if (myEdu >= reqEdu) score += 15;
                else if (myEdu == reqEdu - 1) score += 5;
                else score -= 10;
            }

            // 技能匹配
            int matchedSkills = 0;
            foreach (var req in job.Requirements)
            {
                foreach (var skill in _resume.Skills)
                {
                    if (req.ToLower().Contains(skill.ToLower()) ||
                        skill.ToLower().Contains(req.ToLower()))
                    {
                        matchedSkills++;
                        break;
                    }
                }
            }
            score += matchedSkills * 10;

            // 薪资期望
            if (_resume.ExpectedSalary[0] <= job.SalaryRange[1] &&
                _resume.ExpectedSalary[1] >= job.SalaryRange[0])
            {
                score += 10;
            }

            return Mathf.Clamp(score, 0, 100);
        }

        #endregion

        #region Status

        public JobHuntStatus GetStatus() => _status;

        public void SetStatus(JobHuntStatus status)
        {
            _status = status;
        }

        #endregion

        #region Companies & Jobs

        public List<Company> GetCompanies() => new List<Company>(_companies);

        public Company GetCompany(string id) => _companies.Find(c => c.Id == id);

        public List<JobPosition> GetJobPositions() => new List<JobPosition>(_jobs);

        public JobPosition GetJobPosition(string id) => _jobs.Find(j => j.Id == id);

        public bool IsFetching() => _isFetching;

        /// <summary>
        /// 初始化动态职位（调用 AI 生成）
        /// </summary>
        public void InitializeDynamicJobs(Action onComplete = null)
        {
            if (_isFetching) return;

            _isFetching = true;

            APIService.Instance.GenerateJobs(_resume, 15,
                jobs =>
                {
                    if (jobs != null && jobs.Count > 0)
                    {
                        _jobs.AddRange(jobs);
                    }
                    _isFetching = false;
                    EmitEvent("jobs_updated", null);
                    onComplete?.Invoke();
                },
                error =>
                {
                    Debug.LogWarning($"[JobHuntSystem] Failed to generate jobs: {error}");
                    _isFetching = false;
                    onComplete?.Invoke();
                });
        }

        /// <summary>
        /// 获取更多职位
        /// </summary>
        public void FetchMoreJobs(Action onComplete = null)
        {
            InitializeDynamicJobs(onComplete);
        }

        #endregion

        #region Applications

        public List<Application> GetApplications() => new List<Application>(_applications);

        public Application GetApplication(string id) => _applications.Find(a => a.Id == id);

        /// <summary>
        /// 投递简历
        /// </summary>
        public (bool success, string message) ApplyJob(string jobId)
        {
            var job = GetJobPosition(jobId);
            if (job == null)
            {
                return (false, "职位不存在");
            }

            // 检查是否已投递
            if (_applications.Exists(a => a.JobId == jobId))
            {
                return (false, "已经投递过该职位");
            }

            // 创建申请
            var application = new Application
            {
                Id = $"app_{DateTime.Now.Ticks}",
                JobId = jobId,
                CompanyId = job.CompanyId,
                AppliedDay = _status.CurrentDay,
                Status = ApplicationStatus.Pending
            };

            _applications.Add(application);
            _status.TotalApplications++;

            GameEvents.OnJobApplied?.Invoke(jobId);

            return (true, "投递成功");
        }

        #endregion

        #region Day Advance

        /// <summary>
        /// 推进一天
        /// </summary>
        public DayAdvanceResult AdvanceDay()
        {
            var result = new DayAdvanceResult();
            result.Events = new List<JobHuntEvent>();

            _status.CurrentDay++;
            _status.UnemployedDays++;
            _status.Savings -= 100f;  // 每日开销

            // 处理申请状态更新
            foreach (var app in _applications)
            {
                if (app.Status == ApplicationStatus.Pending)
                {
                    int daysSinceApply = _status.CurrentDay - app.AppliedDay;

                    // 3天后有概率被查看
                    if (daysSinceApply >= 3 && UnityEngine.Random.value < 0.3f)
                    {
                        app.Status = ApplicationStatus.Viewed;
                        var company = GetCompany(app.CompanyId);
                        result.Events.Add(new JobHuntEvent
                        {
                            Type = "application_viewed",
                            Data = new EventData { Company = company }
                        });
                        GameEvents.OnApplicationViewed?.Invoke(app.Id);
                    }
                }
                else if (app.Status == ApplicationStatus.Viewed)
                {
                    // 有概率收到面试邀请或被拒绝
                    float rand = UnityEngine.Random.value;
                    if (rand < 0.2f)
                    {
                        // 邀请面试
                        app.Status = ApplicationStatus.InterviewInvited;
                        app.InterviewRounds.Add(new InterviewRound
                        {
                            Round = 1,
                            Type = InterviewType.Phone,
                            Status = InterviewStatus.Scheduled,
                            ScheduledDay = _status.CurrentDay + UnityEngine.Random.Range(2, 5),
                            ScheduledTime = "14:00",
                            InterviewerName = "HR",
                            InterviewerRole = "招聘专员"
                        });

                        _status.TotalInterviews++;

                        var company = GetCompany(app.CompanyId);
                        result.Events.Add(new JobHuntEvent
                        {
                            Type = "interview_invited",
                            Data = new EventData { Company = company }
                        });
                        GameEvents.OnInterviewInvited?.Invoke(app.Id);
                    }
                    else if (rand < 0.4f)
                    {
                        // 被拒绝
                        app.Status = ApplicationStatus.Rejected;
                        var company = GetCompany(app.CompanyId);
                        result.Events.Add(new JobHuntEvent
                        {
                            Type = "application_rejected",
                            Data = new EventData
                            {
                                Company = company,
                                Reason = "不符合岗位要求"
                            }
                        });
                        GameEvents.OnApplicationRejected?.Invoke(app.Id);
                    }
                }
            }

            // 检查游戏结束条件
            if (_status.Savings <= 0)
            {
                result.Events.Add(new JobHuntEvent { Type = "bankrupt" });
            }
            else if (_status.UnemployedDays >= 90)
            {
                result.Events.Add(new JobHuntEvent { Type = "timeout" });
            }

            // 更新焦虑和信心
            _status.Anxiety = Mathf.Min(100, _status.Anxiety + 2);
            _status.Confidence = Mathf.Max(0, _status.Confidence - 1);

            result.NewDay = _status.CurrentDay;

            return result;
        }

        #endregion

        #region Offer

        public bool AcceptOffer(string applicationId)
        {
            var app = GetApplication(applicationId);
            if (app == null || app.Status != ApplicationStatus.Offer || app.OfferDetails == null)
            {
                return false;
            }

            app.OfferDetails.Status = OfferStatus.Accepted;
            GameEvents.OnOfferAccepted?.Invoke(applicationId);

            return true;
        }

        public void DeclineOffer(string applicationId)
        {
            var app = GetApplication(applicationId);
            if (app?.OfferDetails != null)
            {
                app.OfferDetails.Status = OfferStatus.Declined;
            }
        }

        public (bool success, string message) NegotiateSalary(string applicationId, float requestedSalary)
        {
            var app = GetApplication(applicationId);
            if (app?.OfferDetails == null || !app.OfferDetails.Negotiable)
            {
                return (false, "该 Offer 不支持薪资谈判");
            }

            float currentSalary = app.OfferDetails.BaseSalary;
            float increase = requestedSalary - currentSalary;
            float increasePercent = increase / currentSalary;

            // 根据涨幅决定结果
            if (increasePercent <= 0.05f)
            {
                app.OfferDetails.BaseSalary = requestedSalary;
                return (true, $"公司同意了您的薪资要求: ¥{requestedSalary}");
            }
            else if (increasePercent <= 0.15f)
            {
                float compromise = currentSalary + increase * 0.5f;
                app.OfferDetails.BaseSalary = compromise;
                return (true, $"经过协商，公司给出新的薪资: ¥{compromise:F0}");
            }
            else
            {
                return (false, "您的期望薪资过高，公司无法满足");
            }
        }

        #endregion

        #region Events

        public void OnEvent(Action<string, object> callback)
        {
            _eventListeners.Add(callback);
        }

        public void OffEvent(Action<string, object> callback)
        {
            _eventListeners.Remove(callback);
        }

        private void EmitEvent(string eventName, object data)
        {
            foreach (var listener in _eventListeners)
            {
                listener?.Invoke(eventName, data);
            }
        }

        #endregion
    }
}
