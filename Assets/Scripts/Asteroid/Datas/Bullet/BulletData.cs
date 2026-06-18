using System;
using UnityEngine;

namespace Asteroid.Datas.Bullet
{
    [Serializable]
    public class BulletData
    {
        [SerializeField] private Sprite bulletSprite;
        [Space]
        [SerializeField] private BulletType bulletType;
        [SerializeField] private float speed;
        
        public Sprite BulletSprite => bulletSprite;
        
        public BulletType BulletType => bulletType;
        public float Speed => speed;
    }
}
