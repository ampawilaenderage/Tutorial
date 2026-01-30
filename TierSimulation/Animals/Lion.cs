using Raylib_cs;
using System.Diagnostics;
using System.Numerics;

namespace TierSimulation.Animals
{
    // Löwe - jagt Zebras
    public class Lion : Animal
    {
        public event EventHandler OnGetSleepy;
        private Animal targetZebra = null;

        public Lion(Vector2 startPosition, string name)
            : base(startPosition, Color.Orange, 20, 60, name)
        {
            this.OnGetSleepy += this.Lion_OnGetSleepy;
           
        }

        private void Lion_OnGetSleepy(object? sender, EventArgs e)
        {
            
        }

        public override void Update(float deltaTime, List<Animal> otherAnimals)
        {
            // Nächstes Zebra finden
            Animal? closestZebra = null;
            float closestDistance = float.MaxValue;

            if (this.OnGetSleepy != null)
            {
                this.OnGetSleepy(this,EventArgs.Empty);
            }

            foreach (var animal in otherAnimals)
            {
                if (animal is Zebra)
                {
                    float distance = Vector2.Distance(this.Position, animal.Position);
                    if (distance < closestDistance)
                    {
                        closestDistance = distance;
                        closestZebra = animal;
                    }
                }
            }

            if (closestZebra != null && closestDistance < 150) // Jagdreichweite
            {
                // Zebra jagen
                var dp = closestZebra.Position - this.Position;
                Vector2 directionToZebra = Vector2.Normalize(dp);
                this.Velocity = directionToZebra * this.Speed;

                // prüfe auf erfolg im jagen // evtl mit kampfsimulation
                // und ja... ein tier kann sterben... durch z.b angriff. oder durch alterschwäche.
                // todo: blutige scene muss leider her.
                
            }
            else
            {
                // Zufällig umherwandern
                if (this.random.NextDouble() < 0.02) // 2% Chance pro Frame die Richtung zu ändern
                {
                    this.Velocity = this.GetRandomDirection() * this.Speed * 0.5f; // langsamer wenn nicht jagend
                }
            }

            this.Position += this.Velocity * deltaTime;
            this.BounceOffWalls(800, 600);
        }

        public override void Draw()
        {
            base.Draw();
            // Mähne
            Raylib.DrawCircleV(this.Position, this.Radius + 5, Color.Brown);
            Raylib.DrawCircleV(this.Position, this.Radius, Color);
        }
    }
}