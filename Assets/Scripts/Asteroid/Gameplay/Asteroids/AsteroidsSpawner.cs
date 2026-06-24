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
        private AsteroidData _asteroidData;

        private ObjectPool<AsteroidController> _asteroidsPool;
        private Vector2 _spawnPointLeft;
        private Vector2 _spawnPointRight;

        public event Action<AsteroidData> OnAsteroidDestroyed;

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

            Prewarm(amount);
        }

        private AsteroidController CreateAsteroid()
        {
            var asteroidController = Instantiate(asteroidPrefab, parent);

            asteroidController.Init(ReturnAsteroid);
            asteroidController.OnDestroyedFromDamage += HandleAsteroidDestroyed;
            asteroidController.SetData(_asteroidData);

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
            asteroidController.OnDestroyedFromDamage -= HandleAsteroidDestroyed;
        }

        public AsteroidController SpawnAsteroid()
        {
            return _asteroidsPool.Get();
        }

        private void ReturnAsteroid(AsteroidController asteroidController)
        {
            if (asteroidController.gameObject.activeSelf) _asteroidsPool.Release(asteroidController);
        }

        private void Prewarm(int amount)
        {
            var prewarmList = new System.Collections.Generic.List<AsteroidController>(amount);
            for (int i = 0; i < amount; i++)
            {
                prewarmList.Add(_asteroidsPool.Get());
            }
            foreach (var asteroid in prewarmList)
            {
                _asteroidsPool.Release(asteroid);
            }
        }
        
        private void HandleAsteroidDestroyed(AsteroidData asteroidData)
        {
            OnAsteroidDestroyed?.Invoke(asteroidData);
        }
    }
}