using System;
using UnityEngine;

namespace Asteroid.Datas.Asteroid
{
    [Serializable]
    public class AsteroidData
    {
        [SerializeField] private Sprite asteroidSprite;
        [Space]
        [SerializeField] private AsteroidType asteroidType;
        [SerializeField] private float speed;
        
        public Sprite AsteroidSprite => asteroidSprite;
        
        public AsteroidType AsteroidType => asteroidType;
        public float Speed => speed;
    }
}