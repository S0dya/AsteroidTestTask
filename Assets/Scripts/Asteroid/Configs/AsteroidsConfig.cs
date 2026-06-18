using Asteroid.Datas.Asteroid;
using PT.Base.Configs;
using UnityEngine;

namespace Asteroid.Configs
{
    [CreateAssetMenu(menuName = "Configs/AsteroidsConfig", fileName = "AsteroidsConfig")]
    public class AsteroidsConfig : ScriptableObject
    {
        [SerializeField] private AsteroidData[] asteroidDatas;
        
        public AsteroidData[] AsteroidDatas => asteroidDatas;
    }
}