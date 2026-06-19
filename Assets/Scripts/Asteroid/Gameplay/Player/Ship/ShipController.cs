using System;
using System.Threading;
using Asteroid.Configs;
using Asteroid.Datas.Player;
using Asteroid.Gameplay.Bullets;
using Asteroid.Gameplay.Interfaces;
using Cysharp.Threading.Tasks;
using UniRx;
using UnityEngine;

namespace Asteroid.Gameplay.Player.Ship
{
    public class ShipController : MonoBehaviour, IDamageable
    {
        [SerializeField] private ShipView shipView;
        [SerializeField] private ShipHealthView shipHealthView;
        [SerializeField] private Transform shootingPoint;

        private GameConfig _gameConfig;
        private bool _isMoving;
        private bool _isShooting;

        private ShipModel _model;
        private ShipData _shipData;
        private CancellationTokenSource _shootingCancellationTokenSource;
        private Vector2 _targetPosition;
        private BulletsManager bulletsManager;

        private void Update()
        {
            if (_isMoving)
            {
                Vector3 direction = _targetPosition - (Vector2)transform.position;
                var distance = direction.magnitude;

                if (distance > 0.1f)
                {
                    Vector2 moveDirection = direction.normalized;
                    transform.position += (Vector3)(moveDirection * _gameConfig.PlayerMovementSpeed * Time.deltaTime);
                }
            }
        }

        private void OnDestroy()
        {
            StopShooting();
        }

        public void TakeDamage(int damageAmount)
        {
            _model.Health.TakeDamage(damageAmount);

            shipView.ShowTakeDamage();
            OnTakeDamage?.Invoke(damageAmount);
        }

        public event Action<int> OnTakeDamage;
        public event Action OnHealthBelowMinimum;

        public void Init(ShipData shipData, GameConfig gameConfig, BulletsManager bulletsManager)
        {
            _shipData = shipData;
            _gameConfig = gameConfig;
            this.bulletsManager = bulletsManager;

            _model = new ShipModel();
            _model.SetData(shipData, _gameConfig.PlayerHealth);

            shipView.SetData(shipData);
            shipHealthView.SetHeartsAmount(_gameConfig.PlayerHealth);

            _model.Health.ValueBelowMinimum += health => OnHealthBelowMinimum?.Invoke();

            _model.Health.ValueReactive
                .Subscribe(value => shipHealthView.SetHeartsAmount(value))
                .AddTo(this);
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
            bulletsManager.Shoot(_shipData.BulletType, shootingPoint.position);
        }

        public void MoveTo(Vector2 screenPosition)
        {
            _targetPosition = Camera.main.ScreenToWorldPoint(screenPosition);
            _isMoving = true;
        }

        public void StopMovement()
        {
            _isMoving = false;
        }
    }
}