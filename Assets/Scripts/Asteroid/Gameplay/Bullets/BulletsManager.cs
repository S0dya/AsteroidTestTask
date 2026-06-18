using System.Collections.Generic;
using Asteroid.Configs;
using Asteroid.Datas.Bullet;
using Asteroid.Gameplay.Interfaces;
using PT.GameplayAdditional.Trigger;
using PT.Tools.Debugging;
using UnityEngine;

namespace Asteroid.Gameplay.Bullets
{
    public class BulletsManager : MonoBehaviour
    {
        [SerializeField] private BulletsSpawner bulletsSpawner;
        [SerializeField] private Transform bulletsSpawnerParent;
        [Space]
        [SerializeField] private TargetTrigger returnToPoolTrigger;
        
        private GameConfig _gameConfig;

        private Dictionary<BulletType, BulletsSpawner> _currentSpawners;

        private void Awake()
        {
            returnToPoolTrigger.OnTriggered += ReturnToPool;
        }
        
        public void Init(GameConfig gameConfig, BulletData[] bulletsData)
        {
            _gameConfig = gameConfig;
            CreateSpawners(bulletsData);
            DebugManager.Log(DebugCategory.Bullets, $"bullets manager init, {bulletsData.Length} types");
        }

        private void CreateSpawners(BulletData[] bulletsData)
        {
            _currentSpawners = new Dictionary<BulletType, BulletsSpawner>();
            
            foreach (var bulletData in bulletsData)
            {
                var spawner = Instantiate(bulletsSpawner, bulletsSpawnerParent);
                
                spawner.Init(bulletData, _gameConfig.BulletsPoolAmount);
                
                _currentSpawners.Add(bulletData.BulletType, spawner);
            }
        }

        public void Shoot(BulletType bulletType, Vector2 position)
        {
            if (!_currentSpawners.ContainsKey(bulletType))
            {
                DebugManager.Log(DebugCategory.Bullets, $"no spawner for type: {bulletType}", LogType.Warning);
                return;
            }

            var bulletController = _currentSpawners[bulletType].SpawnBullet();
            bulletController.transform.position = position;
            
            DebugManager.Log(DebugCategory.Bullets, $"shoot {bulletType}");
        }

        private void ReturnToPool(CollisionInfo info)
        {
            var poolReturnable = info.GameObject.GetComponent<IPoolReturnable>();
            
            poolReturnable.ReturnToPool();
        }

        private void OnDestroy()
        {
            returnToPoolTrigger.OnTriggered -= ReturnToPool;
        }
    }
}