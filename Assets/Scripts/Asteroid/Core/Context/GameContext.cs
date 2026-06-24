using Asteroid.Core.Container;
using UnityEngine;

namespace Asteroid.Core.Context
{
    public class GameContext : MonoBehaviour
    {
        public static GameContext Instance { get; private set; }

        public DIContainer Container { get; private set; }
        
        private void Awake()
        {
            if (Instance != null)
            {
                Destroy(gameObject);
            }
            
            Instance = this;
            
            Container = new DIContainer();

            DontDestroyOnLoad(gameObject);
        }
    }
}