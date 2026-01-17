using System.Collections;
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
    /// 面试场景面板 - 对应 TypeScript 的 InterviewScene.ts
    /// </summary>
    public class InterviewPanel : MonoBehaviour
    {
        [Header("面试信息")]
        [SerializeField] private TextMeshProUGUI companyNameText;
        [SerializeField] private TextMeshProUGUI positionNameText;
        [SerializeField] private TextMeshProUGUI roundInfoText;
        [SerializeField] private TextMeshProUGUI interviewerText;

        [Header("问答区")]
        [SerializeField] private TextMeshProUGUI questionText;
        [SerializeField] private TMP_InputField answerInput;
        [SerializeField] private Button submitButton;
        [SerializeField] private TextMeshProUGUI feedbackText;

        [Header("状态")]
        [SerializeField] private ProgressBar progressBar;
        [SerializeField] private TextMeshProUGUI timerText;
        [SerializeField] private TextMeshProUGUI scoreText;

        [Header("结果面板")]
        [SerializeField] private GameObject resultPanel;
        [SerializeField] private TextMeshProUGUI resultTitleText;
        [SerializeField] private TextMeshProUGUI resultDescText;
        [SerializeField] private Button continueButton;
        [SerializeField] private Button exitButton;

        // 面试状态
        private Application _currentApplication;
        private int _currentRound = 1;
        private int _totalRounds = 3;
        private int _currentQuestion = 0;
        private int _questionsPerRound = 3;
        private float _score = 0;
        private float _timeRemaining;
        private float _timePerQuestion = 120f; // 每题2分钟
        private bool _isAnswering = false;
        private Coroutine _timerCoroutine;

        private readonly string[] _interviewerNames = { "张经理", "李总监", "王HR", "赵主管", "刘面试官" };

        private void Start()
        {
            InitializeUI();
            LoadInterviewData();
        }

        private void InitializeUI()
        {
            if (submitButton != null) submitButton.onClick.AddListener(OnSubmitAnswer);
            if (continueButton != null) continueButton.onClick.AddListener(OnContinue);
            if (exitButton != null) exitButton.onClick.AddListener(OnExit);

            if (resultPanel != null) resultPanel.SetActive(false);
        }

        private void LoadInterviewData()
        {
            // 从 JobHuntSystem 获取当前面试的申请
            var jobHunt = JobHuntSystem.Instance;
            if (jobHunt != null)
            {
                var interviews = jobHunt.GetApplicationsByStatus(ApplicationStatus.Interview);
                if (interviews.Count > 0)
                {
                    _currentApplication = interviews[0];
                    StartInterview();
                    return;
                }
            }

            // 如果没有面试数据，返回求职界面
            NotificationManager.Instance?.Warning("提示", "没有待进行的面试");
            GameManager.Instance?.LoadScene("JobHunt");
        }

        private void StartInterview()
        {
            if (_currentApplication == null) return;

            var job = _currentApplication.Job;

            // 显示面试信息
            if (companyNameText != null) companyNameText.text = job.Company.Name;
            if (positionNameText != null) positionNameText.text = job.Title;
            if (roundInfoText != null) roundInfoText.text = $"第 {_currentRound}/{_totalRounds} 轮面试";
            if (interviewerText != null) interviewerText.text = $"面试官: {_interviewerNames[Random.Range(0, _interviewerNames.Length)]}";

            _score = 0;
            _currentQuestion = 0;
            UpdateScoreDisplay();

            // 开始第一个问题
            GenerateQuestion();
        }

        private void GenerateQuestion()
        {
            _currentQuestion++;

            if (feedbackText != null) feedbackText.text = "";
            if (answerInput != null)
            {
                answerInput.text = "";
                answerInput.interactable = true;
            }
            if (submitButton != null) submitButton.interactable = true;

            // 更新进度
            float progress = (float)(_currentQuestion - 1) / (_questionsPerRound * _totalRounds);
            if (progressBar != null) progressBar.SetValue(progress);

            // 调用 API 生成问题
            if (questionText != null) questionText.text = "正在生成问题...";

            var job = _currentApplication.Job;
            var resume = GameState.Instance?.GetResume();

            APIService.Instance?.GetInterviewQuestion(
                job.Title,
                job.Company.Name,
                _currentRound,
                resume,
                response =>
                {
                    if (questionText != null) questionText.text = response.question;
                    _isAnswering = true;
                    StartTimer();
                },
                error =>
                {
                    // 生成备用问题
                    string[] fallbackQuestions = {
                        "请介绍一下你自己。",
                        "你为什么想加入我们公司？",
                        "你最大的优点和缺点是什么？",
                        "描述一个你克服困难的经历。",
                        "你对这个职位的理解是什么？",
                        "你未来五年的职业规划是什么？"
                    };
                    if (questionText != null) questionText.text = fallbackQuestions[Random.Range(0, fallbackQuestions.Length)];
                    _isAnswering = true;
                    StartTimer();
                }
            );
        }

        private void StartTimer()
        {
            _timeRemaining = _timePerQuestion;
            if (_timerCoroutine != null) StopCoroutine(_timerCoroutine);
            _timerCoroutine = StartCoroutine(TimerRoutine());
        }

        private IEnumerator TimerRoutine()
        {
            while (_timeRemaining > 0 && _isAnswering)
            {
                _timeRemaining -= Time.deltaTime;
                UpdateTimerDisplay();
                yield return null;
            }

            if (_isAnswering)
            {
                // 时间到，自动提交
                OnSubmitAnswer();
            }
        }

        private void UpdateTimerDisplay()
        {
            if (timerText == null) return;

            int minutes = Mathf.FloorToInt(_timeRemaining / 60);
            int seconds = Mathf.FloorToInt(_timeRemaining % 60);
            timerText.text = $"{minutes:00}:{seconds:00}";

            // 时间不足30秒变红
            timerText.color = _timeRemaining < 30 ? UIConfig.Colors.Danger : Color.white;
        }

        private void UpdateScoreDisplay()
        {
            if (scoreText != null)
            {
                scoreText.text = $"得分: {_score:F0}";
            }
        }

        private void OnSubmitAnswer()
        {
            if (!_isAnswering) return;
            _isAnswering = false;

            if (_timerCoroutine != null)
            {
                StopCoroutine(_timerCoroutine);
                _timerCoroutine = null;
            }

            string answer = answerInput?.text ?? "";
            if (answerInput != null) answerInput.interactable = false;
            if (submitButton != null) submitButton.interactable = false;

            // 评估答案
            EvaluateAnswer(answer);
        }

        private void EvaluateAnswer(string answer)
        {
            if (feedbackText != null) feedbackText.text = "正在评估...";

            string question = questionText?.text ?? "";
            var job = _currentApplication.Job;

            APIService.Instance?.EvaluateAnswer(
                question,
                answer,
                job.Title,
                response =>
                {
                    float questionScore = response.score;
                    _score += questionScore;
                    UpdateScoreDisplay();

                    // 显示反馈
                    string feedback = response.feedback;
                    if (feedbackText != null)
                    {
                        string colorHex = questionScore >= 70 ? "#4CAF50" : (questionScore >= 50 ? "#FFC107" : "#F44336");
                        feedbackText.text = $"<color={colorHex}>得分: {questionScore:F0}</color>\n{feedback}";
                    }

                    // 延迟后进入下一题或结束
                    StartCoroutine(DelayNextQuestion());
                },
                error =>
                {
                    // 模拟评分
                    float questionScore = Random.Range(40f, 90f);
                    if (string.IsNullOrWhiteSpace(answer)) questionScore *= 0.3f;
                    else if (answer.Length < 20) questionScore *= 0.6f;

                    _score += questionScore;
                    UpdateScoreDisplay();

                    if (feedbackText != null)
                    {
                        string colorHex = questionScore >= 70 ? "#4CAF50" : (questionScore >= 50 ? "#FFC107" : "#F44336");
                        feedbackText.text = $"<color={colorHex}>得分: {questionScore:F0}</color>\n回答已记录";
                    }

                    StartCoroutine(DelayNextQuestion());
                }
            );
        }

        private IEnumerator DelayNextQuestion()
        {
            yield return new WaitForSeconds(2f);

            int totalQuestions = _questionsPerRound * _totalRounds;
            int questionsAnswered = (_currentRound - 1) * _questionsPerRound + _currentQuestion;

            if (_currentQuestion >= _questionsPerRound)
            {
                // 当前轮次结束
                if (_currentRound >= _totalRounds)
                {
                    // 全部轮次结束
                    ShowResult();
                }
                else
                {
                    // 进入下一轮
                    _currentRound++;
                    _currentQuestion = 0;
                    if (roundInfoText != null) roundInfoText.text = $"第 {_currentRound}/{_totalRounds} 轮面试";
                    if (interviewerText != null) interviewerText.text = $"面试官: {_interviewerNames[Random.Range(0, _interviewerNames.Length)]}";

                    NotificationManager.Instance?.Info("轮次更新", $"进入第 {_currentRound} 轮面试");
                    GenerateQuestion();
                }
            }
            else
            {
                GenerateQuestion();
            }
        }

        private void ShowResult()
        {
            if (resultPanel != null) resultPanel.SetActive(true);

            // 计算平均分
            int totalQuestions = _questionsPerRound * _totalRounds;
            float averageScore = _score / totalQuestions;

            bool passed = averageScore >= 60;

            if (resultTitleText != null)
            {
                resultTitleText.text = passed ? "面试通过！" : "面试未通过";
                resultTitleText.color = passed ? UIConfig.Colors.Success : UIConfig.Colors.Danger;
            }

            if (resultDescText != null)
            {
                if (passed)
                {
                    resultDescText.text = $"恭喜！您的平均得分为 {averageScore:F0} 分。\n公司对您的表现非常满意，您将收到 Offer！";
                }
                else
                {
                    resultDescText.text = $"很遗憾，您的平均得分为 {averageScore:F0} 分。\n感谢您参与面试，祝您下次好运！";
                }
            }

            // 更新申请状态
            if (_currentApplication != null)
            {
                var jobHunt = JobHuntSystem.Instance;
                if (jobHunt != null)
                {
                    if (passed)
                    {
                        jobHunt.UpdateApplicationStatus(_currentApplication.Id, ApplicationStatus.Offer);

                        // 生成 Offer
                        var job = _currentApplication.Job;
                        _currentApplication.Offer = new OfferDetails
                        {
                            BaseSalary = job.SalaryMin + (job.SalaryMax - job.SalaryMin) * (averageScore / 100f),
                            Bonus = job.SalaryMin * 0.1f * (averageScore / 100f),
                            Benefits = new[] { "五险一金", "带薪年假", "年终奖" },
                            StartDate = System.DateTime.Now.AddDays(14).ToString("yyyy-MM-dd")
                        };
                    }
                    else
                    {
                        jobHunt.UpdateApplicationStatus(_currentApplication.Id, ApplicationStatus.Rejected);
                    }
                }
            }
        }

        private void OnContinue()
        {
            if (_currentApplication?.Status == ApplicationStatus.Offer)
            {
                // 有 Offer，去查看
                GameManager.Instance?.LoadScene("JobHunt");
            }
            else
            {
                // 继续求职
                GameManager.Instance?.LoadScene("JobHunt");
            }
        }

        private void OnExit()
        {
            GameManager.Instance?.LoadScene("JobHunt");
        }
    }
}
