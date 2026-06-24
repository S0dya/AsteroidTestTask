using System;
using System.Collections;
using Asteroid.Datas.Player;
using Asteroid.Gameplay.Interfaces;
using PT.GameplayAdditional.Models;
using UnityEngine;

namespace Asteroid.Gameplay.Player.Ship
{
    public class ShipView : MonoBehaviour
    {
        [SerializeField] private SpriteRenderer sr;
        [SerializeField] private Transform shootingPoint;
        
        public Vector2 ShootingPoint => shootingPoint.position;
        
        private Vector2 _targetPosition;
        private float _movementSpeed;
        private Coroutine _blinkCoroutine;
        
        public void SetData(ShipData shipData)
        {
            _movementSpeed = shipData.MovementSpeed;
        }

        public void ShowTakeDamage()
        {
            if (_blinkCoroutine != null) StopCoroutine(_blinkCoroutine);
            _blinkCoroutine = StartCoroutine(BlinkAnimation());
        }

        public void SetTargetPosition(Vector2 position)
        {
            _targetPosition = position;
        }
        
        private void Update()
        {
            Vector3 direction = _targetPosition - (Vector2)transform.position;
            var distance = direction.magnitude;

            if (distance > 0.1f)
            {
                Vector2 moveDirection = direction.normalized;
                transform.position += (Vector3)(moveDirection * _movementSpeed * Time.deltaTime);
            }
        }

        private IEnumerator BlinkAnimation()
        {
            var originalColor = sr.color;
            int blinkCount = 3;
            float blinkDuration = 0.1f;

            for (int i = 0; i < blinkCount; i++)
            {
                sr.color = Color.red;
                yield return new WaitForSeconds(blinkDuration);
                sr.color = originalColor;
                yield return new WaitForSeconds(blinkDuration);
            }

            _blinkCoroutine = null;
        }
    }
}