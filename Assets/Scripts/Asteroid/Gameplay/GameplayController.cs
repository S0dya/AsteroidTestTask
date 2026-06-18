using System;
using Asteroid.Core.Context;
using Asteroid.Core.Services.Level;
using Asteroid.Datas.Asteroid;
using Cysharp.Threading.Tasks;
using PT.GameplayAdditional.UI.Windows;
using PT.Tools.Debugging;
using PT.Tools.Windows;
using UniRx;
using UnityEngine;

namespace Asteroid.Gameplay
{
    public class GameplayController
    {
        public readonly ReactiveProperty<int> CurrentDestroyedAsteroids = new();

        public event Action OnGameEnded;

        private LevelService _levelService;
        private WindowsManager _windowsManager;

        private int _goalDestroyedAsteroidsAmount;
        private bool _isVictory;

        public void Init(LevelService levelService, WindowsManager windowsManager)
        {
            _levelService = levelService;
            _windowsManager = windowsManager;

            var levelData = GameContext.SaveData.LevelDataList[GameContext.RuntimeData.SelectedLevelIndex];
            _goalDestroyedAsteroidsAmount = levelData.AsteroidsAmount;
            
            DebugManager.Log(DebugCategory.Gameplay, $"gameplay controller init, goal: {_goalDestroyedAsteroidsAmount}");
            
            Time.timeScale = 1;
        }

        public void OnAsteroidDestroyed(AsteroidData asteroidData)
        {
            CurrentDestroyedAsteroids.Value = Math.Min(CurrentDestroyedAsteroids.Value + 1, _goalDestroyedAsteroidsAmount);

            DebugManager.Log(DebugCategory.Gameplay, $"asteroid destroyed, progress: {CurrentDestroyedAsteroids.Value}/{_goalDestroyedAsteroidsAmount}");

            if (CurrentDestroyedAsteroids.Value == _goalDestroyedAsteroidsAmount)
            {
                Victory();
            }
        }

        public void OnPlayerLostAllHealth()
        {
            DebugManager.Log(DebugCategory.Gameplay, "player lost all health");
            GameOver();
        }

        private void Victory()
        {
            if (_isVictory) return;
            _isVictory = true;

            DebugManager.Log(DebugCategory.Gameplay, "victory");
            OnGameEnded?.Invoke();

            _levelService.CompleteCurrentLevel();

            _windowsManager.Open<GameEndWindow>().Forget();
        }

        private void GameOver()
        {
            if (_isVictory) return;

            DebugManager.Log(DebugCategory.Gameplay, "game over");
            OnGameEnded?.Invoke();

            _windowsManager.Open<GameOverWindow>().Forget();
        }
    }
}