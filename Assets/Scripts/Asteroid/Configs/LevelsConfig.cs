using Asteroid.Datas;
using Asteroid.Datas.Level;
using UnityEngine;

namespace Asteroid.Configs
{
    [CreateAssetMenu(menuName = "Configs/LevelsConfig", fileName = "LevelsConfig")]
    public class LevelsConfig : ScriptableObject
    {
        [SerializeField] private LevelInfo[] levelInfos;
        
        public LevelInfo[] LevelInfos => levelInfos;
    }
}