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
        private BulletData _bulletData;

        private ObjectPool<BulletController> _bulletsPool;

        public void Init(BulletData bulletData, int amount)
        {
            _bulletData = bulletData;

            _bulletsPool = new ObjectPool<BulletController>(
                CreateBullet,
                OnGetBullet,
                OnReleaseBullet,
                defaultCapacity: amount);

            Prewarm(amount);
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
            if (bulletController.gameObject.activeSelf) _bulletsPool.Release(bulletController);
        }

        private void Prewarm(int amount)
        {
            var prewarmList = new System.Collections.Generic.List<BulletController>(amount);
            for (int i = 0; i < amount; i++)
            {
                prewarmList.Add(_bulletsPool.Get());
            }
            foreach (var bullet in prewarmList)
            {
                _bulletsPool.Release(bullet);
            }
        }
    }
}