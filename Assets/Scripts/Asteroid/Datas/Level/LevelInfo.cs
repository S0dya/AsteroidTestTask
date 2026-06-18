using System;
using NaughtyAttributes;
using PT.Tools.Helper;
using UnityEngine;

namespace Asteroid.Datas.Level
{
    [Serializable]
    public class LevelInfo
    {
        [SerializeField][MinMaxSlider(1, 20)] private Vector2Int asteroidsAmount;
        [SerializeField][MinMaxSlider(0.01f, 10)] private Vector2 asteroidsSpeed;
        [SerializeField][MinMaxSlider(0.05f, 4)] private Vector2 asteroidsSpawnDelay;
        [Space]
        [SerializeField] private int backgroundIndex;
        
        
        public int AsteroidsAmount => asteroidsAmount.GetRandomValue();
        public float AsteroidsSpeed => asteroidsSpeed.GetRandomValue();
        public float AsteroidsSpawnDelay => asteroidsSpawnDelay.GetRandomValue();
        
        public int BackgroundIndex => backgroundIndex;
    }
}