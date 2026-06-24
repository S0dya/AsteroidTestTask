using Asteroid.Configs;
using PT.Tools.Save.Services;

namespace PT.Tools.Save
{
    public interface ISaveManager
    {
        void Init(ISaveService saveService, LevelsConfig levelsConfig);
        void Save();
        void Load();

        SaveData SaveData { get; }
    }
}
