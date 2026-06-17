using PT.Base.Configs;
using UnityEngine;

namespace Asteroid.Gameplay.Configs
{
    [CreateAssetMenu(menuName = "Configs/LevelsConfig", fileName = "LevelsConfig")]
    public class LevelsConfig : ScriptableObject
    {
        [SerializeField] private LevelData[] levelDatas;
        
        public LevelData[] LevelDatas => levelDatas;
    }
}