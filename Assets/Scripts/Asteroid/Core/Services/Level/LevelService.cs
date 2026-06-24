using Asteroid.Configs;
using Asteroid.Datas.Level;
using PT.Tools.Debugging;
using PT.Tools.Save;

namespace Asteroid.Core.Services.Level
{
    public class LevelService : ILevelService
    {
        private readonly LevelGenerationService _levelGenerationService = new();
        private LevelsConfig _levelsConfig;
        private ISaveManager _saveManager;
        private SaveData _saveData;
        private RuntimeData _runtimeData;

        public void Init(ISaveManager saveManager, LevelsConfig levelsConfig, SaveData saveData, RuntimeData runtimeData)
        {
            _saveManager = saveManager;
            _levelsConfig = levelsConfig;
            _saveData = saveData;
            _runtimeData = runtimeData;
        }

        public LevelData GetStartLevel(int levelIndex)
        {
            var levelData = GetLevelData(levelIndex);

            if (levelData.Status == LevelStatus.Locked) return null;

            _runtimeData.SelectedLevelIndex = levelIndex;

            if (!levelData.IsGenerated || levelData.Status == LevelStatus.Completed)
            {
                DebugManager.Log(DebugCategory.Level, $"generating level {levelIndex}");
                _levelGenerationService.Generate(levelData, _levelsConfig.LevelInfos[levelIndex]);

                _saveManager.Save();
            }

            DebugManager.Log(DebugCategory.Level, $"start level {levelIndex}");
            return levelData;
        }

        public void CompleteCurrentLevel()
        {
            var list = _saveData.LevelDataList;
            var currentIndex = _runtimeData.SelectedLevelIndex;

            if (list[currentIndex].Status == LevelStatus.Completed) return;

            list[currentIndex].Status = LevelStatus.Completed;

            if (currentIndex < list.Count - 1)
            {
                currentIndex++;

                list[currentIndex].Status = LevelStatus.Unlocked;
            }

            DebugManager.Log(DebugCategory.Level, $"level {_runtimeData.SelectedLevelIndex} completed");
            _saveManager.Save();
        }

        public void RegenerateLevel(int levelIndex)
        {
            var levelData = GetLevelData(levelIndex);

            if (levelData.Status != LevelStatus.Completed) return;

            DebugManager.Log(DebugCategory.Level, $"regenerating level {levelIndex}");
            _levelGenerationService.Generate(levelData, _levelsConfig.LevelInfos[levelIndex]);

            _saveManager.Save();
        }

        private LevelData GetLevelData(int levelIndex)
        {
            return _saveData.LevelDataList[levelIndex];
        }
    }
}