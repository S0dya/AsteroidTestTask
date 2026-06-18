using Asteroid.Core.Services.Level;
using Asteroid.Datas.Level;
using PT.Tools.Save;

namespace Asteroid.Core.Context
{
    public static class GameContext
    {
        public static SaveData SaveData;
        public static RuntimeData RuntimeData;

        public static SaveManager SaveManager;
        
        public static LevelService LevelService;

    }
}