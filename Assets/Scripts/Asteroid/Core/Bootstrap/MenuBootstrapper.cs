using Asteroid.Configs;
using Asteroid.Menu.Map;
using Asteroid.Menu.Windows;
using Cysharp.Threading.Tasks;
using PT.Tools.Debugging;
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
            
            mapController.Init(windowsManager, levelsConfig);
            levelStartWindow.Init(windowsManager);
        }
    }
}