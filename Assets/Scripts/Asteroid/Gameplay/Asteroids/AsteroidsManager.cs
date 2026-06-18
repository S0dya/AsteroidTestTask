using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using Asteroid.Configs;
using Asteroid.Datas.Asteroid;
using Asteroid.Datas.Level;
using Asteroid.Gameplay.Interfaces;
using Cysharp.Threading.Tasks;
using PT.GameplayAdditional.Trigger;
using PT.Tools.Debugging;
using PT.Tools.Helper;
using UnityEngine;

namespace Asteroid.Gameplay.Asteroids
{
    public class AsteroidsManager : MonoBehaviour
    {
        [SerializeField] private AsteroidsSpawner asteroidsSpawner;
        [SerializeField] private Transform asteroidsSpawnerParent;
        [Space]
        [SerializeField] private Transform spawnPointLeft;
        [SerializeField] private Transform spawnPointRight;
        [Space]
        [SerializeField] private TargetTrigger returnToPoolTrigger;

        public event Action<AsteroidData> OnAsteroidDestroyed;
        
        private GameConfig _gameConfig;
        private LevelData _levelData;

        private Dictionary<AsteroidType, AsteroidsSpawner> _currentSpawners = new();
        private CancellationTokenSource _spawningCancellationTokenSource;
        private bool _isSpawning;

        private void Awake()
        {
            returnToPoolTrigger.OnTriggered += ReturnToPool;
        }

        public void Init(GameConfig gameConfig, AsteroidData[] asteroidsDatas)
        {
            _gameConfig = gameConfig;
            CreateSpawners(asteroidsDatas);
            DebugManager.Log(DebugCategory.Asteroids, $"asteroids manager init, {asteroidsDatas.Length} types");
        }

        public void StartSpawning(LevelData levelData)
        {
            _levelData = levelData;
            StopSpawning();
            
            _isSpawning = true;
            
            _spawningCancellationTokenSource = new CancellationTokenSource();
            DebugManager.Log(DebugCategory.Asteroids, $"start spawning, delay: {levelData.AsteroidsSpawnDelay}s");
            SpawnAsteroidsAsync(_spawningCancellationTokenSource.Token).Forget();
        }

        public void StopSpawning()
        {
            _isSpawning = false;
            if (_spawningCancellationTokenSource != null)
            {
                _spawningCancellationTokenSource.Cancel();
                _spawningCancellationTokenSource.Dispose();
                _spawningCancellationTokenSource = null;
            }
            DebugManager.Log(DebugCategory.Asteroids, "stop spawning");
        }

        private void CreateSpawners(AsteroidData[] asteroidsDatas)
        {
            foreach (var asteroidData in asteroidsDatas)
            {
                var spawner = Instantiate(asteroidsSpawner, asteroidsSpawnerParent);

                spawner.Init(asteroidData, _gameConfig.AsteroidsPoolAmount, spawnPointLeft.position, spawnPointRight.position);

                spawner.OnAsteroidDestroyed += HandleAsteroidDestroyed;

                _currentSpawners.Add(asteroidData.AsteroidType, spawner);
            }
            DebugManager.Log(DebugCategory.Asteroids, $"created {_currentSpawners.Count} spawners");
        }

        private async UniTaskVoid SpawnAsteroidsAsync(CancellationToken cancellationToken)
        {
            var spawners = _currentSpawners.Values.ToList();
            
            while (_isSpawning && !cancellationToken.IsCancellationRequested)
            {
                if (_currentSpawners.Count > 0)
                {
                    var randomSpawner = spawners.GetRandomElement();
                    randomSpawner.SpawnAsteroid();
                }

                try
                {
                    await UniTask.Delay(TimeSpan.FromSeconds(_levelData.AsteroidsSpawnDelay), cancellationToken: cancellationToken);
                }
                catch (OperationCanceledException)
                {
                    break;
                }
            }
        }
        
        private void HandleAsteroidDestroyed(AsteroidData data)
        {
            Debug.Log($"AsteroidsManager: HandleAsteroidDestroyed invoked, subscribers: {OnAsteroidDestroyed?.GetInvocationList().Length ?? 0}");
            OnAsteroidDestroyed?.Invoke(data);
        }
        
        private void ReturnToPool(CollisionInfo info)
        {
            var poolReturnable = info.GameObject.GetComponent<IPoolReturnable>();

            poolReturnable.ReturnToPool();
        }

        private void OnDestroy()
        {
            StopSpawning();
            returnToPoolTrigger.OnTriggered -= ReturnToPool;
        }
    }
}