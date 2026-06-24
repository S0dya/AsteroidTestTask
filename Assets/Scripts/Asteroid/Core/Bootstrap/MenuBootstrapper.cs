using Asteroid.Configs;
using Asteroid.Core.Context;
using Asteroid.Core.Services.Level;
using Asteroid.Datas.Level;
using Asteroid.Menu.Map;
using Asteroid.Menu.Windows;
using PT.Tools.Debugging;
using PT.Tools.Save;
using PT.Tools.Windows;
using UnityEngine;

namespace Asteroid.Core.Bootstrap
{
    public class MenuBootstrapper : MonoBehaviour
    {
        [SerializeField] private WindowsManager windowsManager;
        [SerializeField] private LevelsConfig levelsConfig;
        [SerializeField] private MapController mapController;
        [SerializeField] private LevelStartWindow levelStartWindow;

        private void Start()
        {
            DebugManager.Log(DebugCategory.Bootstrap, "menu bootstrapper awake");

            var container = GameContext.Instance.Container;
            var saveManager = container.Resolve<ISaveManager>();
            var runtimeData = container.Resolve<RuntimeData>();
            var levelService = container.Resolve<ILevelService>();
            var saveData = saveManager.SaveData;

            mapController.Init(windowsManager, levelsConfig, saveData);
            levelStartWindow.Init(windowsManager, runtimeData, saveData, levelService);
        }
    }
}