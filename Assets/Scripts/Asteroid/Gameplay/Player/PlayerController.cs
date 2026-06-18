using System;
using Asteroid.Configs;
using Asteroid.Datas.Player;
using Asteroid.Gameplay.Bullets;
using Asteroid.Gameplay.Player.Ship;
using PT.GameplayAdditional.Input;
using PT.Tools.Debugging;
using UnityEngine;

namespace Asteroid.Gameplay.Player
{
    public class PlayerController : MonoBehaviour
    {
        [SerializeField] private ShipController shipPrefab;
        [SerializeField] private InputManager inputManager;

        public event Action OnHealthBelowMinimum;

        private ShipController _shipController;

        public void Init(GameConfig gameConfig, BulletsManager bulletsManager, ShipData shipData)
        {
            _shipController = Instantiate(shipPrefab, transform);
            _shipController.Init(shipData, gameConfig, bulletsManager);
            _shipController.OnHealthBelowMinimum += () => OnHealthBelowMinimum?.Invoke();

            inputManager.OnClick += OnPressed;
            inputManager.OnDrag += OnDrag;
            inputManager.OnRelease += OnRelease;
        }

        public void StopInput()
        {
            inputManager.OnClick -= OnPressed;
            inputManager.OnDrag -= OnDrag;
            inputManager.OnRelease -= OnRelease;
            
            _shipController.StopShooting();
            _shipController.StopMovement();
            
            DebugManager.Log(DebugCategory.Player, "stop input");
        }

        private void OnPressed(Vector2 pos)
        {
            _shipController.StartShooting();
            _shipController.MoveTo(pos);
            DebugManager.Log(DebugCategory.Player, "start shooting");
        }

        private void OnDrag(Vector2 pos)
        {
            _shipController.MoveTo(pos);
        }

        private void OnRelease(Vector2 pos)
        {
            _shipController.StopShooting();
            DebugManager.Log(DebugCategory.Player, "stop shooting");
        }

        private void OnDestroy()
        {
            StopInput();

            _shipController.OnHealthBelowMinimum -= () => OnHealthBelowMinimum?.Invoke();
        }
    }
}