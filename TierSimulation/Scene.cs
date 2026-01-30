
using Raylib_cs;
using System.Numerics;
using TierSimulation.Animals;

namespace TierSimulation
{
    public class Scene
    {
        private readonly int screenWidth = 800;
        private readonly int screenHeight = 600;

        /// <summary>
        /// default constructor - implies the Raylib-Init resp. creates a window with a title raylib can paint on.
        /// </summary>
        public Scene()
        {
            this.init();
        }

        // Tiere erstellen
        private List<Animal> animals = new List<Animal>
            {
                new Lion(new Vector2(600, 400), "Simba"),
                new Lion(new Vector2(50, 500), "Benny"),
                new Zebra(new Vector2(100, 100), "Walter"),
                new Zebra(new Vector2(200, 300), "Franz" ),
                new Zebra(new Vector2(400, 200), "Paul"),
                new Antelope(new Vector2(300, 100), "Susi"),
                new Antelope(new Vector2(500, 300), "Lili"),
                new Antelope(new Vector2(150, 450), "Mia")
            };


        /// <summary>
        /// initialize the scene
        /// </summary>
        private void init()
        {
            Raylib.InitWindow(this.screenWidth, this.screenHeight, "Tier-Simulation - OOP Lernen");
            Raylib.SetTargetFPS(60);
        }

        /// <summary>
        /// Run our scene
        /// </summary>
        public void Run()
        {
            while (!Raylib.WindowShouldClose())
            {
                float deltaTime = Raylib.GetFrameTime();
                this.updateAllAnimals(deltaTime);
                
                Raylib.BeginDrawing();
                this.startDrawing();
                this.drawGrasFx();
                this.drawAllAnimals();
                this.drawLegend();
                Raylib.EndDrawing();
            }
        }

        private void drawAllAnimals()
        {
            foreach (var animal in this.animals)
            {
                if (animal != null) animal.Draw();
            }
        }

        private void updateAllAnimals(float deltaTime)
        {
            // Alle Tiere updaten
            foreach (var animal in this.animals)
            {
                if (animal != null)
                {
                    animal.Update(deltaTime, animals);
                    if (animal.Disposing)
                    {
                        this.killAnimal(animal);
                    }
                }
            }
        }

        /// <summary>
        /// remove animal out of the scene (list), and set it null, 
        /// so it can be disposed by the "garbage collector" (sometime he is on the run)
        /// </summary>
        /// <param name="animal"></param>
        private void killAnimal(Animal? animal)
        {
            if ( (animal!=null) && animal.Disposing) this.animals.Remove(animal);
            animal = null;
        }

        private void startDrawing()
        {
            
            Raylib.ClearBackground(Color.DarkGreen); // Savanne
        }

        private void drawGrasFx()
        {
            // Gras-Effekt
            for (int i = 0; i < 50; i++)
            {
                int x = i * 137 % screenWidth;
                int y = i * 173 % screenHeight;
                Raylib.DrawPixel(x, y, Color.Green);
            }
        }

        /// <summary>
        /// Let scene draw a basic legend top right.
        /// </summary>
        private void drawLegend()
        {
            // Legende
            Raylib.DrawText("Legende:", 10, 10, 20, Color.White);
            Raylib.DrawCircle(20, 40, 8, Color.White);
            Raylib.DrawText("= Zebra (frisst Gras, flieht vor Löwen)", 35, 35, 16, Color.White);

            Raylib.DrawCircle(20, 65, 10, Color.Orange);
            Raylib.DrawText("= Löwe (jagt Zebras)", 35, 60, 16, Color.White);

            Raylib.DrawCircle(20, 90, 6, Color.Beige);
            Raylib.DrawText("= Antilope (sehr schnell, schreckhaft)", 35, 85, 16, Color.White);

            Raylib.DrawText($"Tiere: {animals.Count}", 10, screenHeight - 30, 16, Color.White);
        }

        //exit
        public void Exit()
        {
            Raylib.CloseWindow();
        }
    }
}
