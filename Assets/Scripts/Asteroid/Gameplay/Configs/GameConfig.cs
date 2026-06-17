using PT.Base.Configs;
using UnityEngine;

namespace Asteroid.Gameplay.Configs
{
    [CreateAssetMenu(menuName = "Configs/GameConfig", fileName = "GameConfig")]
    public class GameConfig : BaseGameConfig
    {
        [Space(20)]
        [Header("GAME settings:")]
        [SerializeField] private float gameEndDelay = 1;
        
        public float GameEndDelay => gameEndDelay;
    }
}