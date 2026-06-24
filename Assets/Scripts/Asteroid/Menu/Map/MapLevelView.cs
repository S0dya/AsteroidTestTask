using System;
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

        public event Action<MapLevelView> OnPressed;
        
        public LevelData LevelData { get; private set; }

        public int LevelIndex { get; private set; }

        private void Awake()
        {
            selectButton.onClick.AddListener(() => OnPressed?.Invoke(this));
        }
        
        public void SetData(LevelData levelData, int levelIndex)
        {
            LevelData = levelData;
            LevelIndex = levelIndex;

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