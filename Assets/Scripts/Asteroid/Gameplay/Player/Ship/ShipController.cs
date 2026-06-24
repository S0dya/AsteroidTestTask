using System;
using System.Threading;
using Asteroid.Configs;
using Asteroid.Datas.Player;
using Asteroid.Gameplay.Bullets;
using Asteroid.Gameplay.Common;
using Asteroid.Gameplay.Interfaces;
using Cysharp.Threading.Tasks;
using PT.GameplayAdditional.Models;
using UniRx;
using UnityEngine;

namespace Asteroid.Gameplay.Player.Ship
{
    public class ShipController : IDisposable
    {
        public event Action OnDead;
        
        private ShipData _shipData;
        private GameConfig _gameConfig;
        private BulletsManager _bulletsManager;
        private ShipView _shipView;
        private ShipHealthView _shipHealthView;
        
        private ShipModel _model;
        
        private DamageableEntity _shipDamageableEntity;
        
        private CancellationTokenSource _shootingCancellationTokenSource;
        private CompositeDisposable _disposables = new();
        
        private bool _isShooting;
        
        public ShipController(ShipData shipData, GameConfig gameConfig, BulletsManager bulletsManager, ShipView shipView, ShipHealthView shipHealthView)
        {
            _shipData = shipData;
            _gameConfig = gameConfig;
            _bulletsManager = bulletsManager;
            _shipView = shipView;
            _shipHealthView = shipHealthView;

            _model = new ShipModel();
            _model.SetData(shipData, _gameConfig.PlayerHealth);

            _shipView.SetData(shipData);
            
            _shipDamageableEntity = _shipView.GetComponent<DamageableEntity>();
            _shipDamageableEntity.OnTakeDamage += OnTakeDamage;
            
            _shipHealthView.SetHeartsAmount(_gameConfig.PlayerHealth);

            _model.Health.ValueBelowMinimum += OnHealthBelowMinimum;

            _model.Health.ValueReactive
                .Subscribe(value => _shipHealthView.SetHeartsAmount(value))
                .AddTo(_disposables);
        }

        public void StartShooting()
        {
            StopShooting();

            _isShooting = true;
            _shootingCancellationTokenSource = new CancellationTokenSource();
            ShootingLoop(_shootingCancellationTokenSource.Token).Forget();
        }

        public void StopShooting()
        {
            _isShooting = false;
            if (_shootingCancellationTokenSource != null)
            {
                _shootingCancellationTokenSource.Cancel();
                _shootingCancellationTokenSource.Dispose();
                _shootingCancellationTokenSource = null;
            }
        }
        
        private void OnTakeDamage(int damageAmount)
        {
            _model.Health.TakeDamage(damageAmount);

            _shipView.ShowTakeDamage();
        }
        
        private void OnHealthBelowMinimum(Health health)
        {
            OnDead?.Invoke();
        }
        
        private async UniTaskVoid ShootingLoop(CancellationToken cancellationToken)
        {
            while (_isShooting && !cancellationToken.IsCancellationRequested)
            {
                Shoot();

                try
                {
                    await UniTask.Delay(TimeSpan.FromSeconds(_gameConfig.FireRate),
                        cancellationToken: cancellationToken);
                }
                catch (OperationCanceledException)
                {
                    break;
                }
            }
        }

        private void Shoot()
        {
            _bulletsManager.Shoot(_shipData.BulletType, _shipView.ShootingPoint);
        }

        public void MoveTo(Vector2 worldPosition)
        {
            _shipView.SetTargetPosition(worldPosition);
        }

        public void StopMovement()
        {
            _shipView.SetTargetPosition(_shipView.transform.position);
        }
        
        public void Dispose()
        {
            StopShooting();
            _shipDamageableEntity.OnTakeDamage -= OnTakeDamage;
            _model.Health.ValueBelowMinimum -= OnHealthBelowMinimum;
            _disposables?.Dispose();
        }
    }
}