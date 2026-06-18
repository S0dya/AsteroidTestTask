using Asteroid.Datas.Bullet;
using PT.Base.Configs;
using UnityEngine;

namespace Asteroid.Configs
{
    [CreateAssetMenu(menuName = "Configs/BulletsConfig", fileName = "BulletsConfig")]
    public class BulletsConfig : ScriptableObject
    {
        [SerializeField] private BulletData[] bulletDatas;
        
        public BulletData[] BulletDatas => bulletDatas;
    }
}