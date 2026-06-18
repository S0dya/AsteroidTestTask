using Asteroid.Datas.Player;
using UnityEngine;

namespace Asteroid.Gameplay.Player.Ship
{
    public class ShipView : MonoBehaviour
    {
        [SerializeField] private SpriteRenderer sr;

        public void SetData(ShipData shipData)
        {
            
        }

        public void ShowTakeDamage()
        {
            //blink animation
        }
    }
}