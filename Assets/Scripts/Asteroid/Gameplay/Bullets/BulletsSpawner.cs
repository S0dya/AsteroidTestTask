using Asteroid.Datas.Bullet;
using PT.Tools.Helper;
using UnityEngine;
using UnityEngine.Pool;

namespace Asteroid.Gameplay.Bullets
{
    public class BulletsSpawner : MonoBehaviour
    {
        [SerializeField] private BulletController bulletPrefab;
        [SerializeField] private Transform parent;

        private ObjectPool<BulletController> _bulletsPool;
        private BulletData _bulletData;

        public void Init(BulletData bulletData, int amount)
        {
            _bulletData = bulletData;

            _bulletsPool = new ObjectPool<BulletController>(
                CreateBullet,
                OnGetBullet,
                OnReleaseBullet,
                defaultCapacity: amount);
        }

        private BulletController CreateBullet()
        {
            var bulletController = Instantiate(bulletPrefab, parent);
            
            bulletController.Init(ReturnBullet);
            bulletController.SetData(_bulletData);
            
            return bulletController;
        }

        private void OnGetBullet(BulletController bulletController)
        {
            bulletController.SetActive(true);
        }

        private void OnReleaseBullet(BulletController bulletController)
        {
            bulletController.SetActive(false);
        }

        public BulletController SpawnBullet()
        {
            return _bulletsPool.Get();
        }

        private void ReturnBullet(BulletController bulletController)
        {
            if (bulletController.gameObject.activeSelf)
            {
                _bulletsPool.Release(bulletController);
            }
        }
    }
}
