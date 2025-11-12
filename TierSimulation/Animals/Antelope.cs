using Raylib_cs;
using System.Numerics;

namespace TierSimulation.Animals
{
    // Antilope - sehr schnell, schreckhaft
    public class Antelope : Animal
    {
        private float panicTime = 0;

        public Antelope(Vector2 startPosition, string name)
            : base(startPosition, Color.Beige, 12, 120, name)
        {
        }

        public override void Update(float deltaTime, List<Animal> otherAnimals)
        {
            bool nearPredator = false;
            Vector2 fleeDirection = Vector2.Zero;

            foreach (var animal in otherAnimals)
            {
                if (animal is Lion)
                {
                    float distance = Vector2.Distance(Position, animal.Position);
                    if (distance < 120)
                    {
                        nearPredator = true;
                        Vector2 awayFrom = Vector2.Normalize(Position - animal.Position);
                        fleeDirection += awayFrom;
                    }
                }
            }

            if (nearPredator)
            {
                panicTime = 3.0f; // 3 Sekunden Panik
                Velocity = Vector2.Normalize(fleeDirection) * Speed;
            }
            else if (panicTime > 0)
            {
                panicTime -= deltaTime;
                // Weiter in Panik, aber langsamer werdend
                Velocity *= 0.95f;
            }
            else
            {
                // Entspanntes Grasen
                if (random.NextDouble() < 0.01)
                {
                    Velocity = GetRandomDirection() * Speed * 0.3f;
                }
            }

            Position += Velocity * deltaTime;
            BounceOffWalls(800, 600);
        }
    }
}