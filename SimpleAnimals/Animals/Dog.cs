namespace SimpleAnimals.Animals
{
    public class Dog : AnimalBase
    {
        public Dog(string? name) : base(name)
        {
            this.Sound = "Woof!";
        }
    }
}