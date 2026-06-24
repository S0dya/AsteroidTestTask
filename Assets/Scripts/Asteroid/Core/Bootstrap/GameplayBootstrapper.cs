using Asteroid.Configs;
using Asteroid.Core.Context;
using Asteroid.Core.Services.Level;
using Asteroid.Datas.Level;
using Asteroid.Gameplay;
using Asteroid.Gameplay.Asteroids;
using Asteroid.Gameplay.Bullets;
using Asteroid.Gameplay.Level;
using Asteroid.Gameplay.Player;
using Asteroid.Gameplay.UI;
using PT.GameplayAdditional.UI.Windows;
using PT.Tools.Debugging;
using PT.Tools.Save;
using PT.Tools.Windows;
using UniRx;
using UnityEngine;

namespace Asteroid.Core.Bootstrap
{
    public class GameplayBootstrapper : MonoBehaviour
    {
        [SerializeField] private WindowsManager windowsManager;
        [SerializeField] private GameConfig gameConfig;
        [SerializeField] private AsteroidsConfig asteroidsConfig;
        [SerializeField] private BulletsConfig bulletsConfig;
        [SerializeField] private ShipsConfig shipsConfig;
        [SerializeField] private LevelBackgroundsConfig levelBackgroundsConfig;

        [Space] [SerializeField] private AsteroidsManager asteroidsManagerPrefab;

        [SerializeField] private BulletsManager bulletsManagerPrefab;
        [SerializeField] private PlayerController playerControllerPrefab;
        [SerializeField] private LevelManager levelManagerPrefab;
        [SerializeField] private PlayerProgressView playerProgressViewPrefab;

        [Space] [SerializeField] private PauseWindow pauseWindow;

        [Space] [SerializeField] private Transform gameplayRoot;

        private AsteroidsManager _asteroidsManager;
        private BulletsManager _bulletsManager;

        private GameplayController _gameplayController;
        private LevelManager _levelManager;
        private PlayerController _playerController;
        private PlayerProgressView _playerProgressView;

        private void Awake()
        {
            DebugManager.Log(DebugCategory.Bootstrap, "gameplay bootstrapper awake");

            var container = GameContext.Instance.Container;
            var saveManager = container.Resolve<ISaveManager>();
            var runtimeData = container.Resolve<RuntimeData>();
            var levelService = container.Resolve<ILevelService>();
            
            var saveData = saveManager.SaveData;
            var levelData = saveData.LevelDataList[runtimeData.SelectedLevelIndex];

            DebugManager.Log(DebugCategory.Bootstrap, $"init level {runtimeData.SelectedLevelIndex}");

            _gameplayController = new GameplayController();
            _levelManager = Instantiate(levelManagerPrefab, gameplayRoot);
            _asteroidsManager = Instantiate(asteroidsManagerPrefab, gameplayRoot);
            _bulletsManager = Instantiate(bulletsManagerPrefab, gameplayRoot);
            _playerController = Instantiate(playerControllerPrefab, gameplayRoot);
            _playerProgressView = Instantiate(playerProgressViewPrefab, gameplayRoot);

            _gameplayController.Init(levelService, windowsManager, saveData, runtimeData);
            _levelManager.Init(levelData, levelBackgroundsConfig);

            _asteroidsManager.Init(gameConfig, asteroidsConfig.AsteroidDatas);
            _bulletsManager.Init(gameConfig, bulletsConfig.BulletDatas);

            _playerController.Init(gameConfig, _bulletsManager, shipsConfig.ShipDatas[runtimeData.SelectedShipIndex]);

            _playerProgressView.Init(levelData.AsteroidsAmount);

            pauseWindow.Init(windowsManager);

            _asteroidsManager.OnAsteroidDestroyed += _gameplayController.OnAsteroidDestroyed;
            _playerController.OnDead += _gameplayController.OnPlayerLostAllHealth;
            _gameplayController.OnGameEnded += _asteroidsManager.StopSpawning;
            _gameplayController.OnGameEnded += _playerController.StopInput;

            _gameplayController.CurrentDestroyedAsteroids
                .Subscribe(_playerProgressView.SetProgress).AddTo(_playerProgressView);

            DebugManager.Log(DebugCategory.Bootstrap, "starting asteroid spawning");
            _asteroidsManager.StartSpawning(levelData);
        }

        private void OnDestroy()
        {
            _asteroidsManager.OnAsteroidDestroyed -= _gameplayController.OnAsteroidDestroyed;
            _playerController.OnDead -= _gameplayController.OnPlayerLostAllHealth;
            _gameplayController.OnGameEnded -= _asteroidsManager.StopSpawning;
            _gameplayController.OnGameEnded -= _playerController.StopInput;
        }
    }
}