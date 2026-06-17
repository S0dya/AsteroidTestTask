using UnityEngine;
using UnityEngine.UI;

namespace Asteroid.Menu
{
    public class MenuManager : MonoBehaviour
    {
        [SerializeField] private Button playLevelButton;

        private void Awake()
        {
            playLevelButton.onClick.AddListener(OnPlayLevel);
        }

        private void OnPlayLevel()
        {
            // _windowsManager.Open<ChooseSongWindow>().Forget();
        }
    }
}