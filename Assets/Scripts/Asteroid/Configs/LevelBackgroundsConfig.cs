using UnityEngine;

namespace Asteroid.Configs
{
    [CreateAssetMenu(menuName = "Configs/LevelBackgroundsConfig", fileName = "LevelBackgroundsConfig")]
    public class LevelBackgroundsConfig : ScriptableObject
    {
        [SerializeField] private Sprite[] levelBackgrounds;
        
        public Sprite[] LevelBackgrounds => levelBackgrounds;
        
        public Sprite GetBackground(int index)
        {
            if (index < 0 || index >= levelBackgrounds.Length)
            {
                return null;
            }
            
            return levelBackgrounds[index];
        }
    }
}
