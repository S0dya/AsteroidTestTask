using UnityEngine;

namespace Asteroid.Gameplay.Common
{
    public class MovingEntity : MonoBehaviour
    {
        protected float Speed;
        protected Vector2 Direction;

        protected virtual void Update()
        {
            transform.position += (Vector3)(Direction * Speed * Time.deltaTime);
        }

        public virtual void Init(Vector2 direction, float speed)
        {
            Direction = direction;
            Speed = speed;
        }
    }
}