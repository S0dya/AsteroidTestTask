using PT.Base.Configs;
using UnityEngine;

namespace Asteroid.Configs
{
    [CreateAssetMenu(menuName = "Configs/GameConfig", fileName = "GameConfig")]
    public class GameConfig : BaseGameConfig
    {
        [Space(20)] [SerializeField] private int asteroidsPoolAmount = 10;

        [Space] [SerializeField] private int playerHealth = 3;

        [SerializeField] private float fireRate = 0.5f;

        [Space] [SerializeField] private int bulletsPoolAmount = 10;

        public int AsteroidsPoolAmount => asteroidsPoolAmount;

        public int PlayerHealth => playerHealth;
        public float FireRate => fireRate;

        public int BulletsPoolAmount => bulletsPoolAmount;
    }
}