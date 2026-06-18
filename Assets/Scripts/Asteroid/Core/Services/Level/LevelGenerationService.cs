using Asteroid.Datas.Level;

namespace Asteroid.Core.Services.Level
{
    public class LevelGenerationService
    {
        public void Generate(LevelData levelData, LevelInfo levelInfo)
        {
            levelData.AsteroidsAmount = levelInfo.AsteroidsAmount;
            levelData.AsteroidsSpeed = levelInfo.AsteroidsSpeed;
            levelData.AsteroidsSpawnDelay = levelInfo.AsteroidsSpawnDelay;
            levelData.IsGenerated = true;
            
            levelData.BackgroundIndex = levelInfo.BackgroundIndex;
        }
    }
}