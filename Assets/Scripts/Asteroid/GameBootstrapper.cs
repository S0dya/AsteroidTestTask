using Asteroid.Gameplay.Configs;
using PT.Tools.Loading;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Asteroid
{
    public class GameBootstrapper : MonoBehaviour
    {
        [SerializeField] private GameConfig gameConfig;
        [SerializeField] private LevelsConfig levelsConfig;

        private void Awake()
        {
            
            
            SceneManager.LoadSceneAsync((int)SceneNameEnum.Menu);
        }
    }
}