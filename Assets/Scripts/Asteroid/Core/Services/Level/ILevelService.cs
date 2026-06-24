using Asteroid.Configs;
using Asteroid.Datas.Level;
using PT.Tools.Save;

namespace Asteroid.Core.Services.Level
{
    public interface ILevelService
    {
        void Init(ISaveManager saveManager, LevelsConfig levelsConfig, SaveData saveData, RuntimeData runtimeData);
        LevelData GetStartLevel(int levelIndex);
        void CompleteCurrentLevel();
        void RegenerateLevel(int levelIndex);
    }
}