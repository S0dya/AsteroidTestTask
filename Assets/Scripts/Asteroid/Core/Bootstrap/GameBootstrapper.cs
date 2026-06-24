using Asteroid.Configs;
using Asteroid.Core.Container;
using Asteroid.Core.Context;
using Asteroid.Core.Services.Level;
using Asteroid.Datas.Level;
using PT.Tools.Debugging;
using PT.Tools.Loading;
using PT.Tools.Save;
using PT.Tools.Save.Services;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Asteroid.Core.Bootstrap
{
    public class GameBootstrapper : MonoBehaviour
    {
        [SerializeField] private GameConfig gameConfig;
        [SerializeField] private LevelsConfig levelsConfig;

        private void Start()
        {
            DebugManager.Log(DebugCategory.Bootstrap, "game bootstrapper start");

            var container = GameContext.Instance.Container;
            
            container.Register(new RuntimeData());
            
            ISaveService saveService = new JsonSaveService();
            ISaveManager saveManager = new SaveManager();
            ILevelService levelService = new LevelService();
            
            container.Register(saveManager);
            container.Register(new SaveData());
            container.Register(levelService);
            
            saveManager.Init(saveService, levelsConfig);
            levelService.Init(saveManager, levelsConfig, 
                saveManager.SaveData, container.Resolve<RuntimeData>());
            
            DebugManager.Log(DebugCategory.Bootstrap, "loading menu scene");
            SceneManager.LoadSceneAsync((int)SceneNameEnum.Menu);

            DontDestroyOnLoad(gameObject);
        }
    }
}