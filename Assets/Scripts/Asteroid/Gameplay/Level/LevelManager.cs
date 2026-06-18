using Asteroid.Configs;
using Asteroid.Datas;
using Asteroid.Datas.Level;
using UnityEngine;

namespace Asteroid.Gameplay.Level
{
    public class LevelManager : MonoBehaviour
    {
        [SerializeField] private SpriteRenderer bgSr;

        private LevelBackgroundsConfig _levelBackgroundsConfig;

        public void Init(LevelData levelData, LevelBackgroundsConfig levelBackgroundsConfig)
        {
            _levelBackgroundsConfig = levelBackgroundsConfig;
            bgSr.sprite = _levelBackgroundsConfig.GetBackground(levelData.BackgroundIndex);
        }
    }
}