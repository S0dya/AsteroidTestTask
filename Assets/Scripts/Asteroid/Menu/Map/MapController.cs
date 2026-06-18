using Asteroid.Configs;
using Asteroid.Core.Context;
using Asteroid.Menu.Windows;
using Cysharp.Threading.Tasks;
using PT.Tools.Debugging;
using PT.Tools.Helper;
using PT.Tools.Windows;
using UnityEngine;
using UnityEngine.UI;

namespace Asteroid.Menu.Map
{
    public class MapController : MonoBehaviour
    {
        [SerializeField] private MapLevelView[] levelViews;

        private WindowsManager _windowsManager;
        private LevelsConfig _levelsConfig;

        public void Init(WindowsManager windowsManager, LevelsConfig levelsConfig)
        {
            _windowsManager = windowsManager;
            _levelsConfig = levelsConfig;

            InitMapViews();
            DebugManager.Log(DebugCategory.Level, "map controller init");
        }

        private void InitMapViews()
        {
            DebugManager.Log(DebugCategory.Level, "InitMapViews start");

            for (int i = 0; i < levelViews.Length; i++)
            {
                DebugManager.Log(DebugCategory.Level, $"view {i}");

                if (i < _levelsConfig.LevelInfos.Length)
                {
                    DebugManager.Log(DebugCategory.Level, $"view {i} active");

                    levelViews[i].SetActive(true);

                    DebugManager.Log(DebugCategory.Level, $"view {i} set active");

                    levelViews[i].SetData(GameContext.SaveData.LevelDataList[i], i);

                    DebugManager.Log(DebugCategory.Level, $"view {i} set data");

                    levelViews[i].OnPressed += OnLevelPressed;

                    DebugManager.Log(DebugCategory.Level, $"view {i} subscribed");
                }
                else
                {
                    levelViews[i].SetActive(false);
                }
            }

            DebugManager.Log(DebugCategory.Level, "InitMapViews finished");
        }

        private void OnLevelPressed(MapLevelView levelView)
        {
            DebugManager.Log(DebugCategory.Level, $"level selected: {levelView.LevelIndex}");
            _windowsManager.Open<LevelStartWindow>(levelView.LevelData).Forget();
        }

        private void OnDestroy()
        {
            for (int i = 0; i < levelViews.Length; i++)
            {
                if (i < _levelsConfig.LevelInfos.Length)
                {
                    levelViews[i].OnPressed -= OnLevelPressed;
                }
            }
        }
    }
}