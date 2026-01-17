using System;
using UnityEngine;
using CareerLife.Data;
using Newtonsoft.Json;

namespace CareerLife.Services
{
    /// <summary>
    /// 存档服务 - 使用 PlayerPrefs（WebGL 兼容）
    /// </summary>
    public static class SaveService
    {
        private const string SAVE_KEY = "CareerLife_SaveData";

        [Serializable]
        private class SaveData
        {
            public PlayerInfo Player;
            public Account Account;
            public StockPosition[] Positions;
            public NPCRelationshipEntry[] Relationships;
            public GameTask[] Tasks;
            public GameTime GameTime;
            public GameSettings Settings;
            public string SavedAt;

            // 求职系统数据
            public Resume Resume;
            public JobHuntStatus JobHuntStatus;
        }

        [Serializable]
        private class NPCRelationshipEntry
        {
            public string Key;
            public NPCRelationship Value;
        }

        /// <summary>
        /// 保存游戏
        /// </summary>
        public static void SaveGame()
        {
            try
            {
                var gameState = GameState.Instance;
                var jobHuntSystem = JobHuntSystem.Instance;

                // 转换关系字典为数组
                var relationships = new NPCRelationshipEntry[gameState.Relationships.Count];
                int i = 0;
                foreach (var kvp in gameState.Relationships)
                {
                    relationships[i++] = new NPCRelationshipEntry { Key = kvp.Key, Value = kvp.Value };
                }

                var saveData = new SaveData
                {
                    Player = gameState.Player,
                    Account = gameState.Account,
                    Positions = gameState.Positions.ToArray(),
                    Relationships = relationships,
                    Tasks = gameState.Tasks.ToArray(),
                    GameTime = gameState.Time,
                    Settings = gameState.Settings,
                    SavedAt = DateTime.Now.ToString("o"),

                    // 求职系统
                    Resume = jobHuntSystem?.GetResume(),
                    JobHuntStatus = jobHuntSystem?.GetStatus()
                };

                string json = JsonConvert.SerializeObject(saveData);
                PlayerPrefs.SetString(SAVE_KEY, json);
                PlayerPrefs.Save();

                Debug.Log("[SaveService] Game saved successfully.");
            }
            catch (Exception e)
            {
                Debug.LogError($"[SaveService] Failed to save game: {e.Message}");
            }
        }

        /// <summary>
        /// 加载游戏
        /// </summary>
        public static bool LoadGame()
        {
            try
            {
                if (!PlayerPrefs.HasKey(SAVE_KEY))
                {
                    return false;
                }

                string json = PlayerPrefs.GetString(SAVE_KEY);
                var saveData = JsonConvert.DeserializeObject<SaveData>(json);

                if (saveData == null)
                {
                    return false;
                }

                var gameState = GameState.Instance;

                // 恢复数据
                gameState.Player.Name = saveData.Player.Name;
                gameState.Player.Position = saveData.Player.Position;
                gameState.Player.Salary = saveData.Player.Salary;
                gameState.Player.Day = saveData.Player.Day;
                gameState.Player.Skills = saveData.Player.Skills;

                gameState.Account.Cash = saveData.Account.Cash;
                gameState.Account.StockValue = saveData.Account.StockValue;
                gameState.Account.TotalAssets = saveData.Account.TotalAssets;
                gameState.Account.TodayProfit = saveData.Account.TodayProfit;
                gameState.Account.TotalProfit = saveData.Account.TotalProfit;

                gameState.Positions.Clear();
                if (saveData.Positions != null)
                {
                    gameState.Positions.AddRange(saveData.Positions);
                }

                gameState.Relationships.Clear();
                if (saveData.Relationships != null)
                {
                    foreach (var entry in saveData.Relationships)
                    {
                        gameState.Relationships[entry.Key] = entry.Value;
                    }
                }

                gameState.Tasks.Clear();
                if (saveData.Tasks != null)
                {
                    gameState.Tasks.AddRange(saveData.Tasks);
                }

                gameState.Time.Day = saveData.GameTime.Day;
                gameState.Time.Hour = saveData.GameTime.Hour;
                gameState.Time.Minute = saveData.GameTime.Minute;
                gameState.Time.Weekday = saveData.GameTime.Weekday;

                gameState.Settings.SoundEnabled = saveData.Settings.SoundEnabled;
                gameState.Settings.MusicEnabled = saveData.Settings.MusicEnabled;
                gameState.Settings.AutoSave = saveData.Settings.AutoSave;

                // 恢复求职系统数据
                var jobHuntSystem = JobHuntSystem.Instance;
                if (jobHuntSystem != null && saveData.Resume != null)
                {
                    jobHuntSystem.SetResume(saveData.Resume);
                }
                if (jobHuntSystem != null && saveData.JobHuntStatus != null)
                {
                    jobHuntSystem.SetStatus(saveData.JobHuntStatus);
                }

                Debug.Log($"[SaveService] Game loaded. Saved at: {saveData.SavedAt}");
                return true;
            }
            catch (Exception e)
            {
                Debug.LogError($"[SaveService] Failed to load game: {e.Message}");
                return false;
            }
        }

        /// <summary>
        /// 检查是否有存档
        /// </summary>
        public static bool HasSaveData()
        {
            return PlayerPrefs.HasKey(SAVE_KEY);
        }

        /// <summary>
        /// 删除存档
        /// </summary>
        public static void DeleteSaveData()
        {
            PlayerPrefs.DeleteKey(SAVE_KEY);
            PlayerPrefs.Save();
            Debug.Log("[SaveService] Save data deleted.");
        }
    }
}
