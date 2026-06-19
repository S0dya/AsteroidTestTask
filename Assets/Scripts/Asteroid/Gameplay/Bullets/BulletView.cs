using Asteroid.Datas.Bullet;
using UnityEngine;

namespace Asteroid.Gameplay.Bullets
{
    public class BulletView : MonoBehaviour
    {
        [SerializeField] private SpriteRenderer spriteRenderer;
        [SerializeField] private ParticleSystem hitEffect;

        public void SetData(BulletData bulletData)
        {
            if (spriteRenderer != null && bulletData != null) spriteRenderer.sprite = bulletData.BulletSprite;
        }

        public void PlayHitEffect()
        {
            if (hitEffect != null) hitEffect.Play();
        }
    }
}