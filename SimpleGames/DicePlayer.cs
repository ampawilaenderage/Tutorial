namespace SimpleGames
{
    internal class DicePlayer
    {
        /// <summary>
        /// Create a dice player. He rolls only 1 dice. Hint: If you need more dices, roll multiple times.
        /// </summary>
        public DicePlayer()
        {
        }

        /// <summary>
        /// A fix random genrator as private field. pre initialized.
        /// </summary>
        private Random rnd { get; } = new Random();

        /// <summary>
        /// Roll the "n" dices
        /// </summary>
        /// <returns>Enumerable of bytes. Depending on your initialized DiceCount</returns>
        public byte Roll()
        {
            return (byte)this.rnd.Next(1, 7);
        }
    }
}