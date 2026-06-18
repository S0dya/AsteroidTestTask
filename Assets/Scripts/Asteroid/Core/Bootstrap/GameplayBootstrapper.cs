using Asteroid.Configs;
using Asteroid.Core.Context;
using Asteroid.Core.Services.Level;
using Asteroid.Datas.Level;
using Asteroid.Gameplay;
using Asteroid.Gameplay.Asteroids;
using Asteroid.Gameplay.Bullets;
using Asteroid.Gameplay.Player;
using Asteroid.Gameplay.Player.Ship;
using Asteroid.Gameplay.UI;
using Cysharp.Threading.Tasks;
using PT.GameplayAdditional.UI.Windows;
using PT.Tools.Debugging;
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
        [Space]
        [SerializeField] private AsteroidsManager asteroidsManagerPrefab;
        [SerializeField] private BulletsManager bulletsManagerPrefab;
        [SerializeField] private PlayerController playerControllerPrefab;
        [SerializeField] private Gameplay.Level.LevelManager levelManagerPrefab;
        [SerializeField] private PlayerProgressView playerProgressViewPrefab;
        [Space]
        [SerializeField] private PauseWindow pauseWindow;
        [Space]
        [SerializeField] private Transform gameplayRoot;

        private GameplayController _gameplayController;
        private AsteroidsManager _asteroidsManager;
        private BulletsManager _bulletsManager;
        private PlayerController _playerController;
        private Gameplay.Level.LevelManager _levelManager;
        private PlayerProgressView _playerProgressView;

        private void Awake()
        {
            DebugManager.Log(DebugCategory.Bootstrap, "gameplay bootstrapper awake");
            
            var levelData = GameContext.SaveData.LevelDataList[GameContext.RuntimeData.SelectedLevelIndex];
            var levelService = GameContext.LevelService;

            DebugManager.Log(DebugCategory.Bootstrap, $"init level {GameContext.RuntimeData.SelectedLevelIndex}");
            
            _gameplayController = new GameplayController();
            _levelManager = Instantiate(levelManagerPrefab, gameplayRoot);
            _asteroidsManager = Instantiate(asteroidsManagerPrefab, gameplayRoot);
            _bulletsManager = Instantiate(bulletsManagerPrefab, gameplayRoot);
            _playerController = Instantiate(playerControllerPrefab, gameplayRoot);
            _playerProgressView = Instantiate(playerProgressViewPrefab, gameplayRoot);

            _gameplayController.Init(levelService, windowsManager);
            _levelManager.Init(levelData, levelBackgroundsConfig);

            _asteroidsManager.Init(gameConfig, asteroidsConfig.AsteroidDatas);
            _bulletsManager.Init(gameConfig, bulletsConfig.BulletDatas);

            _playerController.Init(gameConfig, _bulletsManager, shipsConfig.ShipDatas[GameContext.RuntimeData.SelectedShipIndex]);
            
            _playerProgressView.Init(levelData.AsteroidsAmount);
            
            pauseWindow.Init(windowsManager);
            
            _asteroidsManager.OnAsteroidDestroyed += _gameplayController.OnAsteroidDestroyed;
            _playerController.OnHealthBelowMinimum += _gameplayController.OnPlayerLostAllHealth;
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
            _playerController.OnHealthBelowMinimum -= _gameplayController.OnPlayerLostAllHealth;
            _gameplayController.OnGameEnded -= _asteroidsManager.StopSpawning;
            _gameplayController.OnGameEnded -= _playerController.StopInput;
        }
    }
}