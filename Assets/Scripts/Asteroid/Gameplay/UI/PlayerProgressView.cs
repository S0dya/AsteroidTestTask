using TMPro;
using UnityEngine;

namespace Asteroid.Gameplay.UI
{
    public class PlayerProgressView : MonoBehaviour
    {
        [SerializeField] private TextMeshProUGUI progressText;

        private int _maxProgress;
        
        public void Init(int maxProgress)
        {
            _maxProgress = maxProgress;
        }
        
        public void SetProgress(int progress)
        {
            progressText.text = $"{progress}/{_maxProgress}";
        }
    }
}