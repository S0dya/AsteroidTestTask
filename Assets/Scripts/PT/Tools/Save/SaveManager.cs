using System.Collections.Generic;
using Asteroid.Configs;
using Asteroid.Core.Context;
using Asteroid.Datas.Level;
using PT.Tools.Debugging;
using PT.Tools.Save.Services;
using UnityEngine;

namespace PT.Tools.Save
{
    public class SaveManager : ISaveManager
    {
        private ISaveService _saveService;
        private LevelsConfig _levelsConfig;
        
        private bool _canSave;
        private bool _initialized;

        public SaveData SaveData { get; private set; }

        public void Init(ISaveService saveService, LevelsConfig levelsConfig)
        {
            _saveService = saveService;
            _levelsConfig = levelsConfig;
            SaveData = new();

            Load();

            _canSave = true;
            _initialized = true;
        }

        public void Save()
        {
            if (!_initialized || !_canSave)
            {
                DebugManager.Log(DebugCategory.Save, "Attempted save before initialization.", LogType.Warning);
                return;
            }

            _saveService.Save(SaveData);
        }

        public void Load()
        {
            var saveData = _saveService.Load();

            if (saveData == null)
            {
                saveData = CreateDefaultSave();

                SaveData = saveData;

                _saveService.Save(saveData);

                DebugManager.Log(DebugCategory.Save, "Created first-time save.");
            }
            else
            {
                SaveData = saveData;
            }

            _canSave = true;
        }

        private SaveData CreateDefaultSave()
        {
            var levelDataList = new List<LevelData>();

            for (int i = 0; i < _levelsConfig.LevelInfos.Length; i++)
            {
                levelDataList.Add(new LevelData
                {
                    Status = i == 0 ? LevelStatus.Unlocked : LevelStatus.Locked,

                    IsGenerated = false
                });
            }

            return new SaveData
            {
                LevelDataList = levelDataList
            };
        }
    }
}