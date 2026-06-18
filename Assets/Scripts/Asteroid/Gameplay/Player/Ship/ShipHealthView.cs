using UnityEngine;
using UnityEngine.UI;

namespace Asteroid.Gameplay.Player.Ship
{
    public class ShipHealthView : MonoBehaviour
    {
        [SerializeField] private GameObject heartPrefab;
        [SerializeField] private Transform heartsParent;
        [SerializeField] private HorizontalLayoutGroup horizontalLayoutGroup;

        private GameObject[] _hearts;

        public void SetHeartsAmount(int amount)
        {
            if (_hearts != null && _hearts.Length == amount)
            {
                UpdateHearts(amount);
                return;
            }

            CreateHearts(amount);
        }

        private void CreateHearts(int amount)
        {
            ClearHearts();

            _hearts = new GameObject[amount];

            for (int i = 0; i < amount; i++)
            {
                var heart = Instantiate(heartPrefab, heartsParent);
                heart.SetActive(true);
                _hearts[i] = heart;
            }

            // horizontalLayoutGroup.enabled = false;
        }

        private void UpdateHearts(int amount)
        {
            for (int i = 0; i < _hearts.Length; i++)
            {
                _hearts[i].SetActive(i < amount);
            }
        }

        private void ClearHearts()
        {
            if (_hearts == null) return;

            foreach (var heart in _hearts)
            {
                if (heart != null)
                {
                    Destroy(heart);
                }
            }

            _hearts = null;
        }
    }
}