using System;
using Asteroid.Datas.Bullet;
using Asteroid.Gameplay.Common;
using Asteroid.Gameplay.Interfaces;
using PT.GameplayAdditional.Trigger;
using PT.Tools.Debugging;
using UnityEngine;

namespace Asteroid.Gameplay.Bullets
{
    public class BulletController : MonoBehaviour, IPoolReturnable
    {
        [SerializeField] private BulletView view;
        [SerializeField] private TargetTrigger damageableTargetTrigger;
        [SerializeField] private MovingEntity movingEntity;

        private Action<BulletController> _returnToPoolAction;
        private bool _isDestroyed = false;

        private void OnEnable()
        {
            _isDestroyed = false;
        }

        public void Init(Action<BulletController> returnToPoolAction)
        {
            _returnToPoolAction = returnToPoolAction;
            
            damageableTargetTrigger.OnTriggered += OnTriggeredDamageableTarget;
        }

        public void SetData(BulletData bulletData)
        {
            view.SetData(bulletData);
            
            movingEntity.Init(Vector2.up, bulletData.Speed);
        }

        private void OnTriggeredDamageableTarget(CollisionInfo collisionInfo)
        {
            var damageable = collisionInfo.GameObject.GetComponent<IDamageable>();

            if (damageable == null)
            {
                DebugManager.Log(DebugCategory.Gameplay, $"no damageable assigned", LogType.Error);
                return;
            }

            damageable.TakeDamage(1);

            view.PlayHitEffect();
            
            ReturnToPool();
        }

        public void ReturnToPool()
        {
            if (_isDestroyed) return;
            _isDestroyed = true;
            
            _returnToPoolAction?.Invoke(this);
        }

        private void OnDestroy()
        {
            damageableTargetTrigger.OnTriggered -= OnTriggeredDamageableTarget;
        }
    }
}