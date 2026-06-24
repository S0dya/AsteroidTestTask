using Asteroid.Core.Services.Level;
using Asteroid.Datas.Level;
using Cysharp.Threading.Tasks;
using PT.Tools.Loading;
using PT.Tools.Save;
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

        [Space] [SerializeField] private Button[] closeButtons;

        private int _levelIndex;

        private WindowsManager _windowsManager;
        private RuntimeData _runtimeData;
        private SaveData _saveData;
        private ILevelService _levelService;

        private void Awake()
        {
            playButton.onClick.AddListener(OnPlayButtonPressed);

            foreach (var button in closeButtons) button.onClick.AddListener(OnCloseButtonPressed);
        }

        public void Init(WindowsManager windowsManager, RuntimeData runtimeData, SaveData saveData, ILevelService levelService)
        {
            _windowsManager = windowsManager;
            _runtimeData = runtimeData;
            _saveData = saveData;
            _levelService = levelService;
        }

        protected override async UniTask OnOpen()
        {
            if (Payload is LevelData levelData)
            {
                _levelIndex = _saveData.LevelDataList.IndexOf(levelData);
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
            _runtimeData.SelectedLevelIndex = _levelIndex;
            _levelService.GetStartLevel(_levelIndex);

            SceneManager.LoadSceneAsync((int)SceneNameEnum.Game);
        }

        private void OnCloseButtonPressed()
        {
            _windowsManager.Close<LevelStartWindow>().Forget();
        }
    }
}