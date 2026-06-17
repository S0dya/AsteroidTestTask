using Cysharp.Threading.Tasks;
using PT.Tools.Loading;
using PT.Tools.Windows;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace PT.GameplayAdditional.UI.Windows
{
    public class PauseWindow : WindowBase
    {
        [SerializeField] private Button[] resumeButtons;
        [SerializeField] private Button replayButton;
        [SerializeField] private Button menuButton;
        
        private WindowsManager _windowsManager;
        
        public void Init(WindowsManager windowsManager)
        {
            _windowsManager = windowsManager;
        }

        private void Awake()
        {
            foreach (var resumeButton in resumeButtons) resumeButton.onClick.AddListener(OnResume);
            replayButton?.onClick.AddListener(OnReplay);
            menuButton.onClick.AddListener(OnMenu);            
        }

        private void OnResume()
        {
            _windowsManager.Close<PauseWindow>().Forget();
        }
        
        private void OnReplay()
        {
            SceneManager.UnloadSceneAsync((int)SceneNameEnum.Game);
            SceneManager.LoadSceneAsync((int)SceneNameEnum.Game, LoadSceneMode.Additive);
            
            _windowsManager.Close<PauseWindow>().Forget();
        }
        
        private void OnMenu()
        {
            SceneManager.UnloadSceneAsync((int)SceneNameEnum.Game);
            SceneManager.LoadSceneAsync((int)SceneNameEnum.Menu, LoadSceneMode.Additive);

            _windowsManager.Close<PauseWindow>().Forget();
        }
    }
}