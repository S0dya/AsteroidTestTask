using System;
using Asteroid.Datas.Asteroid;
using Asteroid.Gameplay.Common;
using Asteroid.Gameplay.Interfaces;
using PT.GameplayAdditional.Models;
using PT.GameplayAdditional.Trigger;
using PT.Tools.Debugging;
using UnityEngine;

namespace Asteroid.Gameplay.Asteroids
{
    [RequireComponent(typeof(MovingEntity))]
    public class AsteroidController : MonoBehaviour, IPoolReturnable, IDamageable
    {
        [SerializeField] private AsteroidView view;
        [SerializeField] private MovingEntity movingEntity;
        [Space]
        [SerializeField] private TargetTrigger shipDamagerTrigger;

        public event Action<AsteroidData> OnDestroyedFromDamage;
        
        private AsteroidData _asteroidData; 
        private AsteroidModel _model = new(); 

        private Action<AsteroidController> _returnToPoolAction;
        
        private bool _isDestroyed = false;

        private void OnEnable()
        {
            _isDestroyed = false;
        }
        
        public void Init(Action<AsteroidController> returnToPoolAction)
        {
            _returnToPoolAction = returnToPoolAction;
            
            shipDamagerTrigger.OnTriggered += ShipTriggered;
        }

        public void SetData(AsteroidData asteroidData)
        {
            _asteroidData = asteroidData;
            
            view.SetData(_asteroidData);
            
            movingEntity.Init(Vector2.down, _asteroidData.Speed);

            _model.AsteroidType = _asteroidData.AsteroidType;
        }
        
        public void ReturnToPool()
        {
            if (_isDestroyed) return;
            _isDestroyed = true;
            
            _returnToPoolAction?.Invoke(this);
        }

        public void TakeDamage(int damageAmount)
        {
            if (_isDestroyed) return;
            _isDestroyed = true;
            
            OnDestroyedFromDamage?.Invoke(_asteroidData);
            
            _returnToPoolAction?.Invoke(this);
        }

        private void ShipTriggered(CollisionInfo collisionInfo)
        {
            var damageable = collisionInfo.GameObject.GetComponent<IDamageable>();

            if (damageable == null)
            {
                DebugManager.Log(DebugCategory.Gameplay, $"no damageable assigned", LogType.Error);
                return;
            }

            damageable.TakeDamage(1);
        }

        private void OnDestroy()
        {
            shipDamagerTrigger.OnTriggered -= ShipTriggered;
        }
    }
}