using Asteroid.Datas.Player;
using PT.GameplayAdditional.Models;

namespace Asteroid.Gameplay.Player.Ship
{
    public class ShipModel
    {
        private ShipData _shipData;
        public Health Health;

        public void SetData(ShipData shipData, int maxHealth)
        {
            Health = new Health(maxHealth, maxHealth);

            _shipData = shipData;
        }
    }
}