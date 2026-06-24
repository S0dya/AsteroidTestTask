using System;
using Asteroid.Gameplay.Interfaces;
using UnityEngine;

namespace Asteroid.Gameplay.Common
{
    public class DamageableEntity : MonoBehaviour, IDamageable
    {
        public Action<int> OnTakeDamage; 
        
        public void TakeDamage(int damageAmount)
        {
            OnTakeDamage?.Invoke(damageAmount);
        }
    }
}