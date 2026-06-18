using Asteroid.Core.Context;
using Asteroid.Core.Services.Level;
using Asteroid.Datas;
using Asteroid.Datas.Level;
using Cysharp.Threading.Tasks;
using PT.Tools.Loading;
using PT.Tools.Windows;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace Asteroid.Menu.Windows
{
    public class LevelStartWindow : WindowBase
    {
        [SerializeField] private TextMeshProUGUI asteroidsAmountText;
        [SerializeField] private TextMeshProUGUI asteroidsSpeedText;
        [SerializeField] private TextMeshProUGUI asteroidsSpawnDelayText;
        [SerializeField] private Button playButton;
        [Space]
        [SerializeField] private Button[] closeButtons;

        private WindowsManager _windowsManager;
        
        private int _levelIndex;

        private void Awake()
        {
            playButton.onClick.AddListener(OnPlayButtonPressed);
            
            foreach (var button in closeButtons)
            {
                button.onClick.AddListener(OnCloseButtonPressed);
            }
        }

        public void Init(WindowsManager windowsManager)
        {
            _windowsManager = windowsManager;
        }

        protected override async UniTask OnOpen()
        {
            if (Payload is LevelData levelData)
            {
                _levelIndex = GameContext.SaveData.LevelDataList.IndexOf(levelData);
                SetData(levelData);
            }
        }

        private void SetData(LevelData levelData)
        {
            if (levelData.IsGenerated)
            {
                asteroidsAmountText.text = $"amount {levelData.AsteroidsAmount.ToString()}";
                asteroidsSpeedText.text = $"speed {levelData.AsteroidsSpeed.ToString("F2")}";
                asteroidsSpawnDelayText.text = $"spawn delay {levelData.AsteroidsSpawnDelay.ToString("F2")}";
            }
            else
            {
                asteroidsAmountText.text = "amount ???";
                asteroidsSpeedText.text = "speed ???";
                asteroidsSpawnDelayText.text = "spawn delay ???";
            }
        }

        private void OnPlayButtonPressed()
        {
            GameContext.RuntimeData.SelectedLevelIndex = _levelIndex;
            GameContext.LevelService.GetStartLevel(_levelIndex);

            SceneManager.LoadSceneAsync((int)SceneNameEnum.Game);
        }

        private void OnCloseButtonPressed()
        {
            _windowsManager.Close<LevelStartWindow>().Forget();
        }
    }
}