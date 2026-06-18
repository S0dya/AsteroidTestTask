using System;
using Asteroid.Datas;
using Asteroid.Datas.Level;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Asteroid.Menu.Map
{
    public class MapLevelView : MonoBehaviour
    {
        [SerializeField] private Button selectButton;
        [SerializeField] private TextMeshProUGUI levelNumberText;
        [SerializeField] private GameObject lockIcon;

        private LevelData _levelData;
        private int _levelIndex;

        public event Action<MapLevelView> OnPressed;

        public LevelData LevelData => _levelData;
        public int LevelIndex => _levelIndex;

        private void Awake()
        {
            selectButton.onClick.AddListener(() => OnPressed?.Invoke(this));
        }

        public void SetData(LevelData levelData, int levelIndex)
        {
            _levelData = levelData;
            _levelIndex = levelIndex;

            levelNumberText.text = (levelIndex + 1).ToString();
            lockIcon.SetActive(levelData.Status == LevelStatus.Locked);
            selectButton.interactable = levelData.Status != LevelStatus.Locked;
        }

        private void OnDestroy()
        {
            selectButton.onClick.RemoveAllListeners();
        }
    }
}