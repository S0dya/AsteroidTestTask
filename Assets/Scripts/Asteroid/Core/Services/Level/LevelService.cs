using Asteroid.Configs;
using Asteroid.Core.Context;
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

        public void Init(ISaveManager saveManager, LevelsConfig levelsConfig)
        {
            _saveManager = saveManager;
            _levelsConfig = levelsConfig;
        }

        public LevelData GetStartLevel(int levelIndex)
        {
            var levelData = GetLevelData(levelIndex);

            if (levelData.Status == LevelStatus.Locked) return null;

            GameContext.RuntimeData.SelectedLevelIndex = levelIndex;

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
            var list = GameContext.SaveData.LevelDataList;
            var currentIndex = GameContext.RuntimeData.SelectedLevelIndex;

            if (list[currentIndex].Status == LevelStatus.Completed) return;

            list[currentIndex].Status = LevelStatus.Completed;

            if (currentIndex < list.Count - 1)
            {
                currentIndex++;

                list[currentIndex].Status = LevelStatus.Unlocked;
            }

            DebugManager.Log(DebugCategory.Level, $"level {GameContext.RuntimeData.SelectedLevelIndex} completed");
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
            return GameContext.SaveData.LevelDataList[levelIndex];
        }
    }
}