using UnityEngine;
using UnityEngine.SceneManagement;

namespace CareerLife.Core
{
    /// <summary>
    /// 游戏主管理器 - 单例模式
    /// 管理游戏全局状态、场景切换、存档等
    /// </summary>
    public class GameManager : MonoBehaviour
    {
        public static GameManager Instance { get; private set; }

        [Header("Settings")]
        [SerializeField] private bool autoSave = true;
        [SerializeField] private float autoSaveInterval = 60f;

        [Header("State")]
        public bool IsInitialized { get; private set; }
        public bool IsPaused { get; private set; }

        private float _autoSaveTimer;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;
            DontDestroyOnLoad(gameObject);
            Initialize();
        }

        private void Initialize()
        {
            // 初始化各系统
            Debug.Log("[GameManager] Initializing game systems...");

            // 设置目标帧率
            Application.targetFrameRate = 60;

            // 初始化游戏状态
            Data.GameState.Instance.Initialize();

            // 初始化服务
            Services.APIService.Instance.Initialize();
            Services.StockMarket.Instance.Initialize();
            Services.JobHuntSystem.Instance.Initialize();

            IsInitialized = true;
            Debug.Log("[GameManager] Game systems initialized.");
        }

        private void Update()
        {
            if (!IsInitialized || IsPaused) return;

            // 自动存档
            if (autoSave)
            {
                _autoSaveTimer += Time.deltaTime;
                if (_autoSaveTimer >= autoSaveInterval)
                {
                    _autoSaveTimer = 0f;
                    SaveGame();
                }
            }
        }

        #region Scene Management

        public void LoadScene(string sceneName, bool showLoadingScreen = true)
        {
            StartCoroutine(LoadSceneAsync(sceneName, showLoadingScreen));
        }

        private System.Collections.IEnumerator LoadSceneAsync(string sceneName, bool showLoadingScreen)
        {
            if (showLoadingScreen)
            {
                // TODO: 显示加载界面
            }

            var operation = SceneManager.LoadSceneAsync(sceneName);
            operation.allowSceneActivation = false;

            while (operation.progress < 0.9f)
            {
                yield return null;
            }

            operation.allowSceneActivation = true;

            if (showLoadingScreen)
            {
                // TODO: 隐藏加载界面
            }
        }

        public void LoadLanding() => LoadScene("Landing", false);
        public void LoadResumeEdit() => LoadScene("ResumeEdit");
        public void LoadJobHunt() => LoadScene("JobHunt");
        public void LoadInterview() => LoadScene("Interview");
        public void LoadOffice() => LoadScene("Office");
        public void LoadStock() => LoadScene("Stock");
        public void LoadGameOver() => LoadScene("GameOver");

        #endregion

        #region Save/Load

        public void SaveGame()
        {
            Services.SaveService.SaveGame();
            Debug.Log("[GameManager] Game saved.");
        }

        public bool LoadGame()
        {
            bool success = Services.SaveService.LoadGame();
            if (success)
            {
                Debug.Log("[GameManager] Game loaded.");
            }
            return success;
        }

        public bool HasSaveData()
        {
            return Services.SaveService.HasSaveData();
        }

        public void DeleteSaveData()
        {
            Services.SaveService.DeleteSaveData();
            Debug.Log("[GameManager] Save data deleted.");
        }

        #endregion

        #region Game Flow

        public void PauseGame()
        {
            IsPaused = true;
            Time.timeScale = 0f;
            GameEvents.OnGamePaused?.Invoke();
        }

        public void ResumeGame()
        {
            IsPaused = false;
            Time.timeScale = 1f;
            GameEvents.OnGameResumed?.Invoke();
        }

        public void NewGame()
        {
            Data.GameState.Instance.Reset();
            Services.JobHuntSystem.Instance.Reset();
            Services.StockMarket.Instance.Reset();
            DeleteSaveData();
            LoadResumeEdit();
        }

        public void ContinueGame()
        {
            if (HasSaveData())
            {
                LoadGame();
                LoadJobHunt();
            }
            else
            {
                NewGame();
            }
        }

        public void QuitGame()
        {
            SaveGame();
            #if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
            #else
            Application.Quit();
            #endif
        }

        #endregion

        private void OnApplicationPause(bool pauseStatus)
        {
            if (pauseStatus && autoSave)
            {
                SaveGame();
            }
        }

        private void OnApplicationQuit()
        {
            if (autoSave)
            {
                SaveGame();
            }
        }
    }
}
