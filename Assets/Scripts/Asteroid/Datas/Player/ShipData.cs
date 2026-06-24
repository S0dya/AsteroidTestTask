using System;
using Asteroid.Datas.Bullet;
using Asteroid.Gameplay.Player.Ship;
using UnityEngine;

namespace Asteroid.Datas.Player
{
    [Serializable]
    public class ShipData
    {
        [SerializeField] [Min(0.001f)] private ShipView shipPrefab;
        [Space] 
        [SerializeField] [Min(0.001f)] private float shootSpeed = 2;
        [SerializeField] [Min(0.001f)] private float reloadSpeed = 2;
        [Space]
        [SerializeField] [Min(0.001f)] private float movementSpeed;
        [Space] 
        [SerializeField] private BulletType bulletType;

        public ShipView ShipPrefab => shipPrefab;
        
        public float ShootSpeed => shootSpeed;
        public float ReloadSpeed => reloadSpeed;
        
        public float MovementSpeed => movementSpeed;

        public BulletType BulletType => bulletType;
    }
}