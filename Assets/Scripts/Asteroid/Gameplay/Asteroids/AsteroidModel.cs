using Asteroid.Datas.Asteroid;

namespace Asteroid.Gameplay.Asteroids
{
    public class AsteroidModel
    {
        public AsteroidType AsteroidType => Data?.AsteroidType ?? default;
        public float CurrentSpeed { get; private set; }

        public bool IsDestroyed { get; private set; }

        public AsteroidData Data { get; private set; }

        public void SetData(AsteroidData asteroidData)
        {
            Data = asteroidData;
            CurrentSpeed = asteroidData.Speed;
            IsDestroyed = false;
        }

        public void SetDestroyed()
        {
            IsDestroyed = true;
        }

        public void Reset()
        {
            IsDestroyed = false;
            if (Data != null) CurrentSpeed = Data.Speed;
        }
    }
}