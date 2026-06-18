using System.Threading;
using PT.Tools.Loading;
using PT.Tools.Windows;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace PT.GameplayAdditional.UI.Windows
{
    public class GameEndWindow : WindowBase
    {
        [SerializeField] private Button nextLvlButton;
        [SerializeField] private Button menuButton;

        private CancellationTokenSource _openCts;

        private void Awake()
        {
            nextLvlButton.onClick.AddListener(OnNextLevel);
            menuButton.onClick.AddListener(OnMenu);
        }

        private void OnNextLevel()
        {
            // SceneManager.LoadSceneAsync((int)SceneNameEnum.Game);
        }

        private void OnMenu()
        {
            SceneManager.LoadSceneAsync((int)SceneNameEnum.Menu);
        }
    }
}