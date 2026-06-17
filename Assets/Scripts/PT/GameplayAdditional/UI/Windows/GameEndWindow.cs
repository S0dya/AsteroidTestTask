using System;
using System.Threading;
using Cysharp.Threading.Tasks;
using PT.Tools.Helper;
using PT.Tools.Loading;
using PT.Tools.Save;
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

        private WindowsManager _windowsManager;
        private SaveManager _saveManager;

        private CancellationTokenSource _openCts;

        public void Init(WindowsManager windowsManager, SaveManager saveManager)
        {
            _windowsManager = windowsManager;
            _saveManager = saveManager;
        }

        private void Awake()
        {
            nextLvlButton.onClick.AddListener(OnNextLevel);
            menuButton.onClick.AddListener(OnMenu);
        }

        private void OnNextLevel()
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