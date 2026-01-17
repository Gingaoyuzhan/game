using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using CareerLife.Core;
using CareerLife.Data;
using CareerLife.Services;

namespace CareerLife.Scenes
{
    /// <summary>
    /// 办公室场景控制器 - 对应 TypeScript 的 ImprovedOfficeScene.ts
    /// 2.5D 等距视角办公室场景
    /// </summary>
    public class OfficeSceneController : MonoBehaviour
    {
        [Header("World")]
        [SerializeField] private Transform worldContainer;
        [SerializeField] private Transform playerTransform;
        [SerializeField] private SpriteRenderer playerSprite;

        [Header("Camera")]
        [SerializeField] private Camera mainCamera;
        [SerializeField] private float cameraFollowSpeed = 5f;

        [Header("Movement")]
        [SerializeField] private float moveSpeed = 4f;
        [SerializeField] private float worldLimitX = 400f;
        [SerializeField] private float worldLimitY = 400f;

        [Header("UI")]
        [SerializeField] private TMP_InputField commandInput;
        [SerializeField] private Button submitButton;
        [SerializeField] private TextMeshProUGUI logDisplay;
        [SerializeField] private ProgressBar moodBar;
        [SerializeField] private ProgressBar stressBar;
        [SerializeField] private ProgressBar workProgressBar;

        [Header("Prefabs")]
        [SerializeField] private GameObject npcPrefab;
        [SerializeField] private GameObject objectPrefab;

        [Header("Chat Dialog")]
        [SerializeField] private GameObject chatDialog;
        [SerializeField] private TextMeshProUGUI chatNpcName;
        [SerializeField] private TextMeshProUGUI chatResponse;
        [SerializeField] private TMP_InputField chatInput;
        [SerializeField] private Button chatSendButton;
        [SerializeField] private Button chatCloseButton;

        // 场景物品
        private Dictionary<string, SceneObject> _sceneObjects = new();

        // 同事
        private Dictionary<string, ColleagueData> _colleagues = new();

        // 玩家状态
        private int _playerMood = 50;
        private int _stressLevel = 30;
        private int _workProgress = 0;

        // 移动
        private Vector2 _worldPosition;
        private bool _isMoving;
        private float _moveTime;

        // 日志
        private List<string> _actionLog = new();

        // 当前对话 NPC
        private string _currentChatNpc;

        private void Start()
        {
            Initialize();
            CreateOfficeEnvironment();
            CreateColleagues();
            ShowWelcomeMessage();
        }

        private void Initialize()
        {
            // 绑定输入
            if (commandInput != null && submitButton != null)
            {
                submitButton.onClick.AddListener(OnCommandSubmit);
                commandInput.onEndEdit.AddListener(text =>
                {
                    if (Input.GetKeyDown(KeyCode.Return) || Input.GetKeyDown(KeyCode.KeypadEnter))
                    {
                        OnCommandSubmit();
                    }
                });
            }

            // 对话框
            if (chatDialog != null)
            {
                chatDialog.SetActive(false);
            }

            if (chatSendButton != null)
            {
                chatSendButton.onClick.AddListener(OnChatSend);
            }

            if (chatCloseButton != null)
            {
                chatCloseButton.onClick.AddListener(OnChatClose);
            }

            UpdateStatusDisplay();
        }

        private void Update()
        {
            HandleMovement();
            UpdateCamera();
        }

        #region Movement

        private void HandleMovement()
        {
            if (playerTransform == null) return;
            if (chatDialog != null && chatDialog.activeSelf) return;  // 对话中不能移动

            float dx = 0, dy = 0;

            // WASD 或方向键移动
            if (Input.GetKey(KeyCode.A) || Input.GetKey(KeyCode.LeftArrow)) dx -= moveSpeed;
            if (Input.GetKey(KeyCode.D) || Input.GetKey(KeyCode.RightArrow)) dx += moveSpeed;
            if (Input.GetKey(KeyCode.W) || Input.GetKey(KeyCode.UpArrow)) dy -= moveSpeed;
            if (Input.GetKey(KeyCode.S) || Input.GetKey(KeyCode.DownArrow)) dy += moveSpeed;

            _isMoving = dx != 0 || dy != 0;

            if (_isMoving)
            {
                _moveTime += Time.deltaTime;

                // 对角线移动标准化
                if (dx != 0 && dy != 0)
                {
                    dx *= 0.707f;
                    dy *= 0.707f;
                }

                _worldPosition.x += dx * Time.deltaTime * 60f;
                _worldPosition.y += dy * Time.deltaTime * 60f;

                // 限制在办公室内
                _worldPosition.x = Mathf.Clamp(_worldPosition.x, -worldLimitX, worldLimitX);
                _worldPosition.y = Mathf.Clamp(_worldPosition.y, -worldLimitY, worldLimitY);

                // 朝向
                if (playerSprite != null)
                {
                    if (dx < 0) playerSprite.flipX = true;
                    else if (dx > 0) playerSprite.flipX = false;
                }
            }

            // 转换为等距坐标
            Vector2 isoPos = CartToIso(_worldPosition.x, _worldPosition.y);
            playerTransform.localPosition = new Vector3(isoPos.x, isoPos.y, 0);

            // 深度排序
            playerTransform.SetSiblingIndex(CalculateDepthIndex(isoPos.y));
        }

        private void UpdateCamera()
        {
            if (mainCamera == null || playerTransform == null) return;

            Vector3 targetPos = new Vector3(
                playerTransform.position.x,
                playerTransform.position.y,
                mainCamera.transform.position.z
            );

            mainCamera.transform.position = Vector3.Lerp(
                mainCamera.transform.position,
                targetPos,
                cameraFollowSpeed * Time.deltaTime
            );
        }

        /// <summary>
        /// 笛卡尔坐标转等距坐标
        /// </summary>
        private Vector2 CartToIso(float x, float y)
        {
            return new Vector2(x - y, (x + y) / 2f);
        }

        private int CalculateDepthIndex(float isoY)
        {
            // 根据 y 坐标计算渲染顺序
            return Mathf.RoundToInt(-isoY + 2000);
        }

        #endregion

        #region Environment

        private void CreateOfficeEnvironment()
        {
            float spacingX = 180f;
            float spacingY = 150f;

            // 工位
            CreateWorkStation(-spacingX, -spacingY, "YOUR DESK");
            CreateWorkStation(0, -spacingY, "TEAM A-1");
            CreateWorkStation(spacingX, -spacingY, "TEAM A-2");
            CreateWorkStation(-spacingX, 0, "TEAM B-1");
            CreateWorkStation(0, 0, "TEAM B-2");
            CreateWorkStation(spacingX, 0, "TEAM B-3");
            CreateWorkStation(-spacingX, spacingY, "TEAM C-1");
            CreateWorkStation(0, spacingY, "TEAM C-2");
            CreateWorkStation(spacingX, spacingY, "TEAM C-3");

            // 老板办公室
            CreateWorkStation(0, -350, "BOSS OFFICE");

            // 公共设施
            CreateSceneObject(-350, -350, "🥤", "water", "饮水机", "办公室的八卦中心");
            CreateSceneObject(350, -350, "🪴", "plant1", "大绿植", "净化空气的龟背竹");
            CreateSceneObject(350, 350, "🖨️", "printer", "打印机", "经常卡纸的老古董");
            CreateSceneObject(-350, 350, "🛋️", "sofa", "休息区", "短暂逃离工作的避风港");
        }

        private void CreateWorkStation(float x, float y, string label)
        {
            CreateSceneObject(x - 20, y - 10, "💻", $"comp_{x}_{y}", $"{label} 电脑", "正在运行代码...");
            CreateSceneObject(x + 20, y + 10, "☕", $"cup_{x}_{y}", "咖啡杯", "熬夜必备");
        }

        private void CreateSceneObject(float worldX, float worldY, string icon, string id, string name, string description)
        {
            if (objectPrefab == null || worldContainer == null) return;

            Vector2 isoPos = CartToIso(worldX, worldY);

            var go = Instantiate(objectPrefab, worldContainer);
            go.transform.localPosition = new Vector3(isoPos.x, isoPos.y, 0);
            go.name = id;

            var text = go.GetComponentInChildren<TextMeshProUGUI>();
            if (text != null)
            {
                text.text = icon;
            }

            // 交互
            var button = go.GetComponent<Button>();
            if (button != null)
            {
                button.onClick.AddListener(() => OnObjectClick(id, name, description));
            }

            _sceneObjects[id] = new SceneObject
            {
                Id = id,
                Name = name,
                Description = description,
                Transform = go.transform
            };
        }

        #endregion

        #region Colleagues

        private void CreateColleagues()
        {
            var colleagueData = new[]
            {
                ("王老板", 0x000000, 60f, -350f, "公司创始人", 10),
                ("张经理", 0xff4444, 60f, -150f, "项目经理", 20),
                ("李同事", 0x4488ff, 60f, 0f, "前端开发", 50),
                ("王测试", 0xffaa00, 60f, 150f, "测试工程师", 40),
                ("赵行政", 0xff66cc, -300f, 350f, "行政主管", 60)
            };

            foreach (var (name, color, wx, wy, position, relationship) in colleagueData)
            {
                CreateColleague(name, color, wx, wy, position, relationship);
            }
        }

        private void CreateColleague(string name, int color, float wx, float wy, string position, int relationship)
        {
            if (npcPrefab == null || worldContainer == null) return;

            Vector2 isoPos = CartToIso(wx, wy);

            var go = Instantiate(npcPrefab, worldContainer);
            go.transform.localPosition = new Vector3(isoPos.x, isoPos.y, 0);
            go.name = $"NPC_{name}";

            var sprite = go.GetComponent<SpriteRenderer>();
            if (sprite != null)
            {
                sprite.color = new Color(
                    ((color >> 16) & 0xFF) / 255f,
                    ((color >> 8) & 0xFF) / 255f,
                    (color & 0xFF) / 255f
                );
            }

            var label = go.GetComponentInChildren<TextMeshProUGUI>();
            if (label != null)
            {
                label.text = name;
            }

            // 交互
            var button = go.GetComponent<Button>();
            if (button != null)
            {
                string npcName = name;  // 捕获变量
                button.onClick.AddListener(() => OnNpcClick(npcName));
            }

            _colleagues[name] = new ColleagueData
            {
                Name = name,
                Position = position,
                Relationship = relationship,
                Transform = go.transform
            };
        }

        #endregion

        #region Interaction

        private void OnObjectClick(string id, string name, string description)
        {
            AddLog($"你查看了 {name}");
            // TODO: 显示物品详情提示
        }

        private void OnNpcClick(string npcName)
        {
            ShowChatDialog(npcName);
        }

        private void ShowChatDialog(string npcName)
        {
            if (chatDialog == null) return;

            _currentChatNpc = npcName;
            chatDialog.SetActive(true);

            if (chatNpcName != null)
            {
                chatNpcName.text = $"与 {npcName} 对话中...";
            }

            if (chatResponse != null)
            {
                chatResponse.text = $"{npcName}: \"你好，有什么事吗？\"";
            }

            if (chatInput != null)
            {
                chatInput.text = "";
                chatInput.Select();
            }
        }

        private void OnChatSend()
        {
            if (string.IsNullOrEmpty(_currentChatNpc) || chatInput == null) return;

            string message = chatInput.text.Trim();
            if (string.IsNullOrEmpty(message)) return;

            chatInput.text = "";

            if (chatResponse != null)
            {
                chatResponse.text = "正在思考...";
            }

            var player = GameState.Instance?.GetPlayer();
            var playerInfo = new PlayerInfo
            {
                Name = player?.Name ?? "新员工",
                Position = player?.Position ?? "实习生",
                Day = player?.Day ?? 1
            };

            var workplaceStatus = new WorkplaceStatus
            {
                kpi = 50,
                stress = _stressLevel,
                reputation = 50,
                faction = null
            };

            APIService.Instance?.ChatWithNPC(
                _currentChatNpc,
                message,
                playerInfo,
                workplaceStatus,
                response =>
                {
                    if (chatResponse != null)
                    {
                        chatResponse.text = $"{_currentChatNpc}: \"{response.npc_response}\"";
                    }

                    if (response.relationship_change != 0)
                    {
                        GameState.Instance?.UpdateRelationship(_currentChatNpc, response.relationship_change);
                        NotificationManager.Instance?.Info("关系变化",
                            $"{_currentChatNpc} 对你的好感 {(response.relationship_change > 0 ? "+" : "")}{response.relationship_change}");
                    }
                },
                error =>
                {
                    if (chatResponse != null)
                    {
                        chatResponse.text = "系统: 通讯中断，请重试。";
                    }
                }
            );
        }

        private void OnChatClose()
        {
            if (chatDialog != null)
            {
                chatDialog.SetActive(false);
            }
            _currentChatNpc = null;
        }

        #endregion

        #region Commands

        private void OnCommandSubmit()
        {
            if (commandInput == null) return;

            string command = commandInput.text.Trim();
            if (string.IsNullOrEmpty(command)) return;

            commandInput.text = "";
            ProcessCommand(command);
        }

        private void ProcessCommand(string command)
        {
            AddLog($"你: {command}");

            string lower = command.ToLower();

            if (lower.Contains("工作") || lower.Contains("代码") || lower.Contains("电脑"))
            {
                _playerMood -= 5;
                _stressLevel += 5;
                _workProgress += 10;
                AddLog("你努力工作了一会儿...");
            }
            else if (lower.Contains("摸鱼") || lower.Contains("刷手机") || lower.Contains("休息"))
            {
                _playerMood += 10;
                _stressLevel -= 5;
                _workProgress -= 5;
                AddLog("你偷偷摸鱼放松了一下...");
            }
            else if (lower.Contains("砸") || lower.Contains("攻击") || lower.Contains("打"))
            {
                _playerMood -= 20;
                _stressLevel += 30;

                // 视觉反馈
                StartCoroutine(ScreenShake());

                AddLog("你做出了极端行为！！！");
                NotificationManager.Instance?.Error("严重警告", "暴力行为可能导致被开除！");
            }
            else
            {
                AddLog("你尝试了一些事情...");
            }

            // 限制数值范围
            _playerMood = Mathf.Clamp(_playerMood, 0, 100);
            _stressLevel = Mathf.Clamp(_stressLevel, 0, 100);
            _workProgress = Mathf.Clamp(_workProgress, 0, 100);

            UpdateStatusDisplay();
            CheckTriggers();
        }

        private System.Collections.IEnumerator ScreenShake()
        {
            if (mainCamera == null) yield break;

            Vector3 originalPos = mainCamera.transform.position;
            float duration = 0.5f;
            float elapsed = 0f;

            while (elapsed < duration)
            {
                float x = Random.Range(-0.1f, 0.1f) * (1 - elapsed / duration);
                float y = Random.Range(-0.1f, 0.1f) * (1 - elapsed / duration);

                mainCamera.transform.position = originalPos + new Vector3(x, y, 0);

                elapsed += Time.deltaTime;
                yield return null;
            }

            mainCamera.transform.position = originalPos;
        }

        #endregion

        #region Status

        private void UpdateStatusDisplay()
        {
            if (moodBar != null)
            {
                moodBar.SetValue(_playerMood / 100f);
                moodBar.SetColor(_playerMood >= 60 ? UIConfig.Colors.Success :
                    _playerMood >= 30 ? UIConfig.Colors.Warning : UIConfig.Colors.Danger);
            }

            if (stressBar != null)
            {
                stressBar.SetValue(_stressLevel / 100f);
                stressBar.SetColor(_stressLevel >= 70 ? UIConfig.Colors.Danger :
                    _stressLevel >= 40 ? UIConfig.Colors.Warning : UIConfig.Colors.Success);
            }

            if (workProgressBar != null)
            {
                workProgressBar.SetValue(_workProgress / 100f);
                workProgressBar.SetColor(UIConfig.Colors.Primary);
            }
        }

        private void CheckTriggers()
        {
            if (_workProgress >= 100)
            {
                NotificationManager.Instance?.Success("恭喜", "你完成了今天的工作！老板注意到你了...");
                _workProgress = 0;
            }

            if (_stressLevel >= 100)
            {
                NotificationManager.Instance?.Error("压力爆表", "你精神崩溃了，需要休息！");
                _stressLevel = 50;
                _playerMood = 20;
            }

            if (_playerMood <= 10)
            {
                NotificationManager.Instance?.Warning("警告", "你的心情极度低落，考虑离职吗？");
            }
        }

        #endregion

        #region Log

        private void AddLog(string text)
        {
            _actionLog.Insert(0, text);
            if (_actionLog.Count > 8)
            {
                _actionLog.RemoveAt(_actionLog.Count - 1);
            }

            if (logDisplay != null)
            {
                logDisplay.text = string.Join("\n", _actionLog);
            }
        }

        private void ShowWelcomeMessage()
        {
            AddLog("欢迎来到职场！");
            AddLog("你可以在下方输入任何想做的事...");
            AddLog("点击同事可以与他们对话");
            AddLog("系统: AI会判断你行为的后果");
        }

        #endregion

        #region Data Classes

        private class SceneObject
        {
            public string Id;
            public string Name;
            public string Description;
            public Transform Transform;
        }

        private class ColleagueData
        {
            public string Name;
            public string Position;
            public int Relationship;
            public Transform Transform;
        }

        #endregion
    }
}
