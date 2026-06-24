using Asteroid.Configs;
using Asteroid.Datas.Level;
using Asteroid.Menu.Windows;
using Cysharp.Threading.Tasks;
using PT.Tools.Debugging;
using PT.Tools.Helper;
using PT.Tools.Save;
using PT.Tools.Windows;
using UnityEngine;

namespace Asteroid.Menu.Map
{
    public class MapController : MonoBehaviour
    {
        [SerializeField] private MapLevelView[] levelViews;
        private LevelsConfig _levelsConfig;
        private SaveData _saveData;

        private WindowsManager _windowsManager;

        public void Init(WindowsManager windowsManager, LevelsConfig levelsConfig, SaveData saveData)
        {
            _windowsManager = windowsManager;
            _levelsConfig = levelsConfig;
            _saveData = saveData;

            InitMapViews();
            DebugManager.Log(DebugCategory.Level, "map controller init");
        }

        private void InitMapViews()
        {
            DebugManager.Log(DebugCategory.Level, "InitMapViews start");

            for (var i = 0; i < levelViews.Length; i++)
            {
                DebugManager.Log(DebugCategory.Level, $"view {i}");

                if (i < _levelsConfig.LevelInfos.Length)
                {
                    DebugManager.Log(DebugCategory.Level, $"view {i} active");

                    levelViews[i].SetActive(true);

                    DebugManager.Log(DebugCategory.Level, $"view {i} set active");

                    levelViews[i].SetData(_saveData.LevelDataList[i], i);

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
            for (var i = 0; i < levelViews.Length; i++)
                if (i < _levelsConfig.LevelInfos.Length)
                    levelViews[i].OnPressed -= OnLevelPressed;
        }
    }
}