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
        
        private void Awake()
        {
            restartButton.onClick.AddListener(OnRestart);
            menuButton.onClick.AddListener(OnMenu);
        }
        
        private void OnRestart()
        {
            SceneManager.LoadSceneAsync((int)SceneNameEnum.Game);
        }
        private void OnMenu()
        {
            SceneManager.LoadSceneAsync((int)SceneNameEnum.Menu);
        }
    }
}