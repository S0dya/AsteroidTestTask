using System;
using Asteroid.Datas.Bullet;
using UnityEngine;

namespace Asteroid.Datas.Player
{
    [Serializable]
    public class ShipData
    {
        [SerializeField] private Sprite shipSprite;
        [Space]
        [SerializeField][Min(0.001f)] private float shootSpeed = 2;
        [SerializeField][Min(0.001f)] private float reloadSpeed = 2;
        [Space]
        [SerializeField] private BulletType bulletType;

        public Sprite ShipSprite => shipSprite;
        
        public float ShootSpeed => shootSpeed;
        public float ReloadSpeed => reloadSpeed;
        
        public BulletType BulletType => bulletType;
    }
}