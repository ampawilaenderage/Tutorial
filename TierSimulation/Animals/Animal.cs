using Raylib_cs;
using System.Numerics;

namespace TierSimulation.Animals
{
    // Basis-Klasse für alle Tiere
    public abstract class Animal
    {
        public Vector2 Position { get; set; }
        public Vector2 Velocity { get; set; }
        public Color Color { get; set; }
        public float Radius { get; set; }
        public float Speed { get; set; }
        public string Name { get; protected set; }


        // todo: alda. Ein Tier hat ja wohl keinen Zufallsgenerator als Herz... oder? der gehört hier nicht hin.!!
        protected Random random = new Random();

        public Animal(Vector2 startPosition, Color color, float radius, float speed, string name)
        {
            this.Position = startPosition;
            this.Color = color;
            this.Radius = radius;
            this.Speed = speed;
            this.Velocity = GetRandomDirection() * speed;
            this.Name = name;
        }

        public abstract void Update(float deltaTime, List<Animal> otherAnimals);

        public virtual void Draw()
        {
            Raylib.DrawCircleV(Position, Radius, Color);
            // Richtungsanzeiger
            Vector2 direction = Vector2.Normalize(Velocity) * (Radius + 10);
            Raylib.DrawLineV(Position, Position + direction, Color.White);

            // output the name
            Raylib.DrawText(this.Name, (int)this.Position.X - 10, (int)this.Position.Y - (int)this.Radius - 10, 10, Color.White);
        }

        protected Vector2 GetRandomDirection()
        {
            float angle = (float)(random.NextDouble() * Math.PI * 2);
            return new Vector2((float)Math.Cos(angle), (float)Math.Sin(angle));
        }

        protected void BounceOffWalls(int screenWidth, int screenHeight)
        {
            if (Position.X <= Radius || Position.X >= screenWidth - Radius)
                Velocity = new Vector2(-Velocity.X, Velocity.Y);

            if (Position.Y <= Radius || Position.Y >= screenHeight - Radius)
                Velocity = new Vector2(Velocity.X, -Velocity.Y);

            // Position korrigieren falls außerhalb
            Position = new Vector2(
                Math.Clamp(Position.X, Radius, screenWidth - Radius),
                Math.Clamp(Position.Y, Radius, screenHeight - Radius)
            );
        }
    }
}