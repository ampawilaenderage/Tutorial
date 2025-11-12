namespace SimpleAnimal2.Animals
{
    public class Snail : AnimalBase
    {
        public Snail(string name) : base(name)
        {
            this.Sound = ":)";
        }

        /// <summary>
        /// A snail adapts the Shout - or did you have ever heard snails talkin? :) maybe??
        /// </summary>
        public override void Shout()
        {
            Console.WriteLine($"Also hier ist die Schnecke {this.Name}, und ich erbe meinen Ruf 'Shout()'.");
            Console.WriteLine($"... gut, ich gehorche mal, und lass mal das vererbte 'walten'...");
            base.Shout();
            Console.WriteLine($"ok. Aber ich bin ja speziell, und werde jetzt noch was hinzudichten...");
            Console.WriteLine($"Menschen wissen eigentlich nicht, dass rufen alles ist, was ich kann, aber ich denke also bin ich.");
        }
    }
}