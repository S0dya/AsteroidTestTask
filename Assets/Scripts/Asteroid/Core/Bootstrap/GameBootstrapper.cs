using Asteroid.Configs;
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
            
            ISaveService saveService = new JsonSaveService();
            var saveManager = new SaveManager();
            saveManager.Init(saveService, levelsConfig);            
            
            var levelService = new LevelService();
            levelService.Init(saveManager, levelsConfig);
            
            GameContext.RuntimeData = new RuntimeData();
            GameContext.SaveManager = saveManager;
            GameContext.LevelService = levelService;
            
            DebugManager.Log(DebugCategory.Bootstrap, "loading menu scene");
            SceneManager.LoadSceneAsync((int)SceneNameEnum.Menu);
            
            DontDestroyOnLoad(gameObject);
        }
    }
}