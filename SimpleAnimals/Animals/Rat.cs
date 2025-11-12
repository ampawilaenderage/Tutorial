namespace SimpleAnimals.Animals
{
    public class Rat : AnimalBase
    {
        public Rat(string? name) : base(name)
        {
            this.Sound = "Eeeeek!";
        }
    }
}