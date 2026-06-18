using Asteroid.Datas.Player;
using PT.Base.Configs;
using UnityEngine;

namespace Asteroid.Configs
{
    [CreateAssetMenu(menuName = "Configs/ShipsConfig", fileName = "ShipsConfig")]
    public class ShipsConfig : ScriptableObject
    {
        [SerializeField] private ShipData[] shipDatas;
        
        public ShipData[] ShipDatas => shipDatas;
    }
}