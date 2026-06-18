using System;
using UnityEngine;

namespace Asteroid.Datas.Level
{
    [Serializable]
    public class LevelData
    {
        public LevelStatus Status;
        public bool IsGenerated;
        
        public int AsteroidsAmount;
        public float AsteroidsSpeed;
        public float AsteroidsSpawnDelay;
        
        public int BackgroundIndex;
    }
    
    public enum LevelStatus
    {
        Locked,
        Unlocked,
        Completed,
    }
}