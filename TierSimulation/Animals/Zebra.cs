using Raylib_cs;
using System.Numerics;

namespace TierSimulation.Animals
{
    // Zebra - friedlich, frisst Gras, flieht vor Löwen
    public class Zebra : Animal
    {
        private float timeSinceDirectionChange = 0;
        private float directionChangeInterval = 2.0f; // alle 2 Sekunden Richtung ändern

        public Zebra(Vector2 startPosition, string name)
            : base(startPosition, Color.White, 15, 80, name)
        {
        }

        public override void Update(float deltaTime, List<Animal> otherAnimals)
        {
            // Vor Löwen fliehen
            Vector2 fleeDirection = Vector2.Zero;
            foreach (var animal in otherAnimals)
            {
                if (animal is Lion lion)
                {
                    float distance = Vector2.Distance(Position, lion.Position);
                    if (distance < 100) // Fluchtdistanz
                    {
                        Vector2 awayFromLion = Vector2.Normalize(Position - lion.Position);
                        fleeDirection += awayFromLion;
                    }
                }
            }

            if (fleeDirection != Vector2.Zero)
            {
                // Flucht-Modus
                Velocity = Vector2.Normalize(fleeDirection) * Speed * 1.5f; // schneller beim Fliehen
            }
            else
            {
                // Normales Verhalten - gelegentlich Richtung ändern
                timeSinceDirectionChange += deltaTime;
                if (timeSinceDirectionChange > directionChangeInterval)
                {
                    Velocity = GetRandomDirection() * Speed;
                    timeSinceDirectionChange = 0;
                    directionChangeInterval = 1 + (float)random.NextDouble() * 3; // 1-4 Sekunden
                }
            }

            Position += Velocity * deltaTime;
            BounceOffWalls(800, 600);
        }

        public override void Draw()
        {
            base.Draw();
            // Schwarze Streifen für Zebra-Look
            Raylib.DrawCircleV(Position + new Vector2(-5, 0), 3, Color.Black);
            Raylib.DrawCircleV(Position + new Vector2(5, 0), 3, Color.Black);
        }
    }
}