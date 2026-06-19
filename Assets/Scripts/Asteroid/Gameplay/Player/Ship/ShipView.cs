using System.Collections;
using Asteroid.Datas.Player;
using UnityEngine;

namespace Asteroid.Gameplay.Player.Ship
{
    public class ShipView : MonoBehaviour
    {
        [SerializeField] private SpriteRenderer sr;

        public void SetData(ShipData shipData)
        {
            if (sr != null && shipData != null) sr.sprite = shipData.ShipSprite;
        }

        public void ShowTakeDamage()
        {
            StartCoroutine(BlinkAnimation());
        }

        private IEnumerator BlinkAnimation()
        {
            var originalColor = sr.color;
            sr.color = Color.red;
            yield return new WaitForSeconds(0.1f);
            sr.color = originalColor;
        }
    }
}