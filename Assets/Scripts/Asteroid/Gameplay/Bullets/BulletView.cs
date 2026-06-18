using Asteroid.Datas.Bullet;
using UnityEngine;

namespace Asteroid.Gameplay.Bullets
{
    public class BulletView : MonoBehaviour
    {
        [SerializeField] private SpriteRenderer spriteRenderer;
        
        public void SetData(BulletData bulletData)
        {
            spriteRenderer.sprite = bulletData.BulletSprite;
        }
        
        public void PlayHitEffect()
        {
               
        }
    }
}