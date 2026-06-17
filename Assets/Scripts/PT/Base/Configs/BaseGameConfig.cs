using PT.Base.Platform;
using UnityEngine;

namespace PT.Base.Configs
{
    [CreateAssetMenu(menuName = "Configs/GameConfig", fileName = "GameConfig")]
    public class BaseGameConfig : ScriptableObject
    {
        [SerializeField] private PlatformTypeEnum platformType;
        [SerializeField] private float loadingAnimationDuration = 0.01f;
        
        public PlatformTypeEnum PlatformType => platformType;
        public float LoadingAnimationDuration => loadingAnimationDuration;
    }
}