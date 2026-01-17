using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;
using UnityEngine;
using UnityEngine.Networking;
using CareerLife.Data;
using Newtonsoft.Json;

namespace CareerLife.Services
{
    /// <summary>
    /// API 服务 - 对应 TypeScript 的 APIService.ts
    /// 与后端通信，获取 AI 对话响应
    /// </summary>
    public class APIService : MonoBehaviour
    {
        public static APIService Instance { get; private set; }

        [Header("API Settings")]
        [SerializeField] private string baseUrl = "";  // 生产环境使用相对路径

        // 对话历史
        private Dictionary<string, List<ChatMessage>> _conversationHistory = new();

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
            // 开发环境设置
            #if UNITY_EDITOR
            baseUrl = "http://localhost:8000";
            #endif

            Debug.Log($"[APIService] Initialized with base URL: {baseUrl}");
        }

        #region NPC Chat

        /// <summary>
        /// 与 NPC 对话
        /// </summary>
        public void ChatWithNPC(
            string npcName,
            string playerMessage,
            PlayerInfo playerInfo,
            WorkplaceStatus workplaceStatus,
            Action<ChatResponse> onSuccess,
            Action<string> onError)
        {
            StartCoroutine(ChatWithNPCCoroutine(npcName, playerMessage, playerInfo, workplaceStatus, onSuccess, onError));
        }

        private IEnumerator ChatWithNPCCoroutine(
            string npcName,
            string playerMessage,
            PlayerInfo playerInfo,
            WorkplaceStatus workplaceStatus,
            Action<ChatResponse> onSuccess,
            Action<string> onError)
        {
            // 获取对话历史
            if (!_conversationHistory.TryGetValue(npcName, out var history))
            {
                history = new List<ChatMessage>();
                _conversationHistory[npcName] = history;
            }

            var request = new ChatRequest
            {
                npc_name = npcName,
                player_message = playerMessage,
                conversation_history = history,
                player_info = new PlayerInfoDto
                {
                    name = playerInfo.Name,
                    position = playerInfo.Position,
                    day = playerInfo.Day
                },
                workplace_status = workplaceStatus
            };

            string json = JsonConvert.SerializeObject(request);
            byte[] bodyRaw = Encoding.UTF8.GetBytes(json);

            using var webRequest = new UnityWebRequest($"{baseUrl}/api/chat", "POST");
            webRequest.uploadHandler = new UploadHandlerRaw(bodyRaw);
            webRequest.downloadHandler = new DownloadHandlerBuffer();
            webRequest.SetRequestHeader("Content-Type", "application/json");

            yield return webRequest.SendWebRequest();

            if (webRequest.result == UnityWebRequest.Result.Success)
            {
                try
                {
                    var response = JsonConvert.DeserializeObject<ChatResponse>(webRequest.downloadHandler.text);

                    // 更新对话历史
                    history.Add(new ChatMessage { role = "player", content = playerMessage });
                    history.Add(new ChatMessage { role = npcName, content = response.npc_response });

                    // 只保留最近10条
                    while (history.Count > 10)
                    {
                        history.RemoveAt(0);
                    }

                    onSuccess?.Invoke(response);
                }
                catch (Exception e)
                {
                    onError?.Invoke($"解析响应失败: {e.Message}");
                }
            }
            else
            {
                // 返回备用响应
                onSuccess?.Invoke(GetFallbackResponse(npcName));
            }
        }

        private ChatResponse GetFallbackResponse(string npcName)
        {
            var responses = new Dictionary<string, string[]>
            {
                ["张经理"] = new[] { "嗯，继续努力。", "有什么事？", "工作进度如何？" },
                ["李同事"] = new[] { "嘿~", "最近忙吗？", "听说了吗..." },
                ["王前辈"] = new[] { "年轻人，慢慢来。", "有什么问题？", "想当年..." }
            };

            if (!responses.TryGetValue(npcName, out var npcResponses))
            {
                npcResponses = responses["李同事"];
            }

            return new ChatResponse
            {
                npc_response = npcResponses[UnityEngine.Random.Range(0, npcResponses.Length)],
                emotion = "neutral",
                relationship_change = 0
            };
        }

        public void ClearHistory(string npcName = null)
        {
            if (string.IsNullOrEmpty(npcName))
            {
                _conversationHistory.Clear();
            }
            else
            {
                _conversationHistory.Remove(npcName);
            }
        }

        #endregion

        #region Job Generation

        /// <summary>
        /// 生成招聘职位列表
        /// </summary>
        public void GenerateJobs(Resume playerResume, int count, Action<List<JobPosition>> onSuccess, Action<string> onError)
        {
            StartCoroutine(GenerateJobsCoroutine(playerResume, count, onSuccess, onError));
        }

        private IEnumerator GenerateJobsCoroutine(Resume playerResume, int count, Action<List<JobPosition>> onSuccess, Action<string> onError)
        {
            var request = new
            {
                player_resume = playerResume,
                count = count
            };

            string json = JsonConvert.SerializeObject(request);
            byte[] bodyRaw = Encoding.UTF8.GetBytes(json);

            using var webRequest = new UnityWebRequest($"{baseUrl}/api/jobs/generate", "POST");
            webRequest.uploadHandler = new UploadHandlerRaw(bodyRaw);
            webRequest.downloadHandler = new DownloadHandlerBuffer();
            webRequest.SetRequestHeader("Content-Type", "application/json");

            yield return webRequest.SendWebRequest();

            if (webRequest.result == UnityWebRequest.Result.Success)
            {
                try
                {
                    var jobs = JsonConvert.DeserializeObject<List<JobPosition>>(webRequest.downloadHandler.text);
                    onSuccess?.Invoke(jobs);
                }
                catch (Exception e)
                {
                    onError?.Invoke($"解析职位数据失败: {e.Message}");
                }
            }
            else
            {
                onError?.Invoke($"生成职位失败: {webRequest.error}");
            }
        }

        #endregion

        #region Interview

        /// <summary>
        /// 生成面试问题
        /// </summary>
        public void GenerateInterviewQuestion(
            object playerInfo,
            object companyInfo,
            object jobInfo,
            object roundInfo,
            List<ChatMessage> history,
            Action<InterviewQuestionResponse> onSuccess,
            Action<string> onError)
        {
            StartCoroutine(GenerateInterviewQuestionCoroutine(playerInfo, companyInfo, jobInfo, roundInfo, history, onSuccess, onError));
        }

        private IEnumerator GenerateInterviewQuestionCoroutine(
            object playerInfo,
            object companyInfo,
            object jobInfo,
            object roundInfo,
            List<ChatMessage> history,
            Action<InterviewQuestionResponse> onSuccess,
            Action<string> onError)
        {
            var request = new
            {
                player_info = playerInfo,
                company_info = companyInfo,
                job_info = jobInfo,
                round_info = roundInfo,
                conversation_history = history ?? new List<ChatMessage>()
            };

            string json = JsonConvert.SerializeObject(request);
            byte[] bodyRaw = Encoding.UTF8.GetBytes(json);

            using var webRequest = new UnityWebRequest($"{baseUrl}/api/interview/question", "POST");
            webRequest.uploadHandler = new UploadHandlerRaw(bodyRaw);
            webRequest.downloadHandler = new DownloadHandlerBuffer();
            webRequest.SetRequestHeader("Content-Type", "application/json");

            yield return webRequest.SendWebRequest();

            if (webRequest.result == UnityWebRequest.Result.Success)
            {
                try
                {
                    var response = JsonConvert.DeserializeObject<InterviewQuestionResponse>(webRequest.downloadHandler.text);
                    onSuccess?.Invoke(response);
                }
                catch (Exception e)
                {
                    onError?.Invoke($"解析面试问题失败: {e.Message}");
                }
            }
            else
            {
                // 返回备用问题
                onSuccess?.Invoke(new InterviewQuestionResponse
                {
                    question = "能介绍一下你自己吗？",
                    sample_answer = "您好，我叫求职者，很荣幸参加面试...",
                    type = "personal",
                    display_type = "自我介绍"
                });
            }
        }

        #endregion

        #region Market Data

        /// <summary>
        /// 获取市场数据
        /// </summary>
        public void GetMarketData(Action<MarketDataResponse> onSuccess, Action<string> onError)
        {
            StartCoroutine(GetMarketDataCoroutine(onSuccess, onError));
        }

        private IEnumerator GetMarketDataCoroutine(Action<MarketDataResponse> onSuccess, Action<string> onError)
        {
            using var webRequest = UnityWebRequest.Get($"{baseUrl}/api/market");

            yield return webRequest.SendWebRequest();

            if (webRequest.result == UnityWebRequest.Result.Success)
            {
                try
                {
                    var response = JsonConvert.DeserializeObject<MarketDataResponse>(webRequest.downloadHandler.text);
                    onSuccess?.Invoke(response);
                }
                catch (Exception e)
                {
                    onError?.Invoke($"解析市场数据失败: {e.Message}");
                }
            }
            else
            {
                onError?.Invoke($"获取市场数据失败: {webRequest.error}");
            }
        }

        #endregion

        #region Status Check

        /// <summary>
        /// 检查服务状态
        /// </summary>
        public void CheckStatus(Action<StatusResponse> onSuccess, Action<string> onError)
        {
            StartCoroutine(CheckStatusCoroutine(onSuccess, onError));
        }

        private IEnumerator CheckStatusCoroutine(Action<StatusResponse> onSuccess, Action<string> onError)
        {
            using var webRequest = UnityWebRequest.Get($"{baseUrl}/api/status");

            yield return webRequest.SendWebRequest();

            if (webRequest.result == UnityWebRequest.Result.Success)
            {
                try
                {
                    var response = JsonConvert.DeserializeObject<StatusResponse>(webRequest.downloadHandler.text);
                    onSuccess?.Invoke(response);
                }
                catch (Exception e)
                {
                    onError?.Invoke($"解析状态响应失败: {e.Message}");
                }
            }
            else
            {
                onError?.Invoke($"检查状态失败: {webRequest.error}");
            }
        }

        #endregion
    }

    #region DTO Classes

    [Serializable]
    public class ChatMessage
    {
        public string role;
        public string content;
    }

    [Serializable]
    public class PlayerInfoDto
    {
        public string name;
        public string position;
        public int day;
    }

    [Serializable]
    public class WorkplaceStatus
    {
        public int kpi;
        public int stress;
        public int reputation;
        public string faction;
    }

    [Serializable]
    public class ChatRequest
    {
        public string npc_name;
        public string player_message;
        public List<ChatMessage> conversation_history;
        public PlayerInfoDto player_info;
        public WorkplaceStatus workplace_status;
    }

    [Serializable]
    public class ChatResponse
    {
        public string npc_response;
        public string emotion;
        public int relationship_change;
    }

    [Serializable]
    public class InterviewQuestionResponse
    {
        public string question;
        public string sample_answer;
        public string type;
        public string display_type;
    }

    [Serializable]
    public class MarketDataResponse
    {
        public List<MarketStock> stocks;
        public List<MarketFund> funds;
        public string timestamp;
    }

    [Serializable]
    public class MarketStock
    {
        public string code;
        public string name;
        public float price;
        public float change;
    }

    [Serializable]
    public class MarketFund
    {
        public string code;
        public string name;
        public float nav;
        public float change;
    }

    [Serializable]
    public class StatusResponse
    {
        public string status;
        public string service;
        public string timestamp;
        public bool ai_available;
    }

    #endregion
}
