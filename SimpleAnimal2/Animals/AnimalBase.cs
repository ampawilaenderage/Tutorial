namespace SimpleAnimal2.Animals
{
    public class AnimalBase
    {
        /// <summary>
        /// ext. construction...
        /// </summary>
        /// <param name="name">no animal without name, this is NOT nullable, and dont give empty name, else i will except!</param>
        /// <param name="sound"></param>
        /// <exception cref="InvalidDataException">If name is empty or invalid, this exception will occur.</exception>
        public AnimalBase(string name)
        {
            // todo: Hier das ist komisch... ist das wirklich so gut hier, oder ...?
            if (name.Trim().Length==0 )
            {
                throw new InvalidDataException($"{this.TypeName}: Invalid animal name given. Trimmed length is zero!?");
            }
            this.Name = name;
        }

        public string Sound { get; protected set; } = "";
        public string TypeName => this.GetType().Name;
        public string Name { get; private set; } = "";

        /// <summary>
        /// Base functionality of a shout... :)
        /// </summary>
        public virtual void Shout()
        {
            Console.WriteLine($"{this.TypeName} {this.Name}: {this.Sound}");
        }
    }
}