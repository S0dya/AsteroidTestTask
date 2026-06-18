using System;
using Asteroid.Datas.Asteroid;
using PT.Tools.Helper;
using UnityEngine;
using UnityEngine.Pool;

namespace Asteroid.Gameplay.Asteroids
{
    public class AsteroidsSpawner : MonoBehaviour
    {
        [SerializeField] private AsteroidController asteroidPrefab;
        [SerializeField] private Transform parent;

        public event Action<AsteroidData> OnAsteroidDestroyed;

        private ObjectPool<AsteroidController> _asteroidsPool;
        private AsteroidData _asteroidData;
        private Vector2 _spawnPointLeft;
        private Vector2 _spawnPointRight;

        public void Init(AsteroidData asteroidData, int amount, Vector2 spawnPointLeft, Vector2 spawnPointRight)
        {
            _asteroidData = asteroidData;
            _spawnPointLeft = spawnPointLeft;
            _spawnPointRight = spawnPointRight;

            _asteroidsPool = new ObjectPool<AsteroidController>(
                CreateAsteroid,
                OnGetAsteroid,
                OnReleaseAsteroid,
                OnDestroyAsteroid,
                defaultCapacity: amount);
        }

        private AsteroidController CreateAsteroid()
        {
            var asteroidController = Instantiate(asteroidPrefab, parent);
            
            asteroidController.Init(ReturnAsteroid);
            asteroidController.OnDestroyedFromDamage += OnAsteroidDestroyed;
            asteroidController.SetData(_asteroidData);
            
            Debug.Log($"AsteroidsSpawner: Created asteroid, OnAsteroidDestroyed subscribers: {OnAsteroidDestroyed?.GetInvocationList().Length ?? 0}");
            
            return asteroidController;
        }

        private void OnGetAsteroid(AsteroidController asteroidController)
        {
            asteroidController.transform.position = Utils.GetRandomBetweenVectors(_spawnPointLeft, _spawnPointRight);
            asteroidController.SetActive(true);
        }

        private void OnReleaseAsteroid(AsteroidController asteroidController)
        {
            asteroidController.SetActive(false);
        }

        private void OnDestroyAsteroid(AsteroidController asteroidController)
        {
            asteroidController.OnDestroyedFromDamage -= OnAsteroidDestroyed;
        }

        public AsteroidController SpawnAsteroid()
        {
            return _asteroidsPool.Get();
        }

        private void ReturnAsteroid(AsteroidController asteroidController)
        {
            if (asteroidController.gameObject.activeSelf)
            {
                _asteroidsPool.Release(asteroidController);
            }
        }
    }
}