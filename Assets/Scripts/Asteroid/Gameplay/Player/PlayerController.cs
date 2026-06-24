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
        [SerializeField] private ShipHealthView shipHealthViewPrefab;
        [SerializeField] private InputManager inputManager;

        public event Action OnDead;
        
        private ShipController _shipController;
        private Camera _cam;

        private void Awake()
        {
            _cam = Camera.main;
        }
        
        public void Init(GameConfig gameConfig, BulletsManager bulletsManager, ShipData shipData)
        {
            var shipView = Instantiate(shipData.ShipPrefab, transform);
            var shipHealthView = Instantiate(shipHealthViewPrefab, transform);
            _shipController = new ShipController(shipData, gameConfig, bulletsManager, shipView, shipHealthView);
            
            _shipController.OnDead += OnShipDead;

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
            _shipController.MoveTo(_cam.ScreenToWorldPoint(pos));
            DebugManager.Log(DebugCategory.Player, "start shooting");
        }

        private void OnDrag(Vector2 pos)
        {
            _shipController.MoveTo(_cam.ScreenToWorldPoint(pos));
        }

        private void OnRelease(Vector2 pos)
        {
            _shipController.StopShooting();
            DebugManager.Log(DebugCategory.Player, "stop shooting");
        }
        
        private void OnShipDead() => OnDead?.Invoke();
        
        private void OnDestroy()
        {
            StopInput();

            _shipController.OnDead -= OnShipDead;
            _shipController?.Dispose();
        }
    }
}