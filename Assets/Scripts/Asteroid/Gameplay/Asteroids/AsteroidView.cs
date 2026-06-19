using Asteroid.Datas.Asteroid;
using Asteroid.Gameplay.Common;
using UnityEngine;

namespace Asteroid.Gameplay.Asteroids
{
    public class AsteroidView : MonoBehaviour
    {
        [SerializeField] private SpriteRenderer spriteRenderer;
        [SerializeField] private MovingEntity movingEntity;

        public void SetData(AsteroidData asteroidData)
        {
            spriteRenderer.sprite = asteroidData.AsteroidSprite;
        }
    }
}