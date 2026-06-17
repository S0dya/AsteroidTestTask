using Cysharp.Threading.Tasks;
using PT.Tools.Loading;
using PT.Tools.Save;
using PT.Tools.Windows;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace PT.GameplayAdditional.UI.Windows
{
    public class GameOverWindow : WindowBase
    {
        [SerializeField] private Button restartButton;
        [SerializeField] private Button menuButton;
        
        private WindowsManager _windowsManager;
        private SaveManager _saveManager;
        
        public void Init(WindowsManager windowsManager, SaveManager saveManager)
        {
            _windowsManager = windowsManager;
            _saveManager = saveManager;
        }

        private void Awake()
        {
            restartButton.onClick.AddListener(OnRestart);
            menuButton.onClick.AddListener(OnMenu);
        }
        
        private void OnRestart()
        {
            SceneManager.UnloadSceneAsync((int)SceneNameEnum.Game);
            SceneManager.LoadSceneAsync((int)SceneNameEnum.Game, LoadSceneMode.Additive);
        }
        private void OnMenu()
        {
            _saveManager.Save();
            
            SceneManager.UnloadSceneAsync((int)SceneNameEnum.Game);
            SceneManager.LoadSceneAsync((int)SceneNameEnum.Menu, LoadSceneMode.Additive);
        }
    }
}