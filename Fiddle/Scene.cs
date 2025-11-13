
using System.Collections;
using System.Text.RegularExpressions;

namespace Fiddle
{



    internal class Scene
    {

        private string getMatchInfoString(Match m)
        {
            var nl = Environment.NewLine;
            return $"--- Match ---{nl}"
                + $"Value: {m.Value}"
                ;
        }

        public Scene()
        {
        }

        internal int Run(string[] args)
        {
            int result = 0;
            var pattern = @"(?<WORD>\w+)";
            var prompt = "Wechstaben verbuchseln: ";
            var random = new Random();
            var askUser = false;

            while (true)
            {
                var userInput = "";

                Console.WriteLine();
                if (askUser)
                {
                    Console.Write($"{prompt} (x für ende): ");
                    userInput = Console.ReadLine() ?? "";
                    if (userInput.Trim().ToLower() == "x") break;
                }
                else
                {
                    userInput = "Sehr verehrtes Publikum";
                }

                // regex split words...
                var matches = Regex.Matches(userInput, pattern);

                // we build up a word-list
                List<string> wordList = new();
                foreach (Match m in matches)
                {
                    wordList.Add(m.Value);
                }

                // in the wordlist take the first letters form all words an mix em.
                // switch between 1 and list-count times...
                var wc = wordList.Count;
                var swCount = random.Next(wc+1);
                for (int i = 0; i < swCount; i++)
                {
                    // 2 random words in list (indices)
                    var wordNrA = random.Next(wc);
                    var wordNrB = random.Next(wc);
                    
                    // same index -> second index +1 , but limit to 0..listcount
                    if (wordNrA == wordNrB) wordNrB = (wordNrB + 1) % wc;

                    // 2 words - we want to exchange the first letters (including the neighbors case)
                    var w1 = wordList[wordNrA];
                    var w2 = wordList[wordNrB];

                    // the first letters...
                    var w1l1 = w1[0];
                    var w2l1 = w2[0];

                    // check the word letter's case (is upper?)
                    var w1l1_up = char.IsUpper(w1l1);
                    var w2l1_up = char.IsUpper(w2l1);

                    // put both word first letters to lower (trick)
                    var w1l1_final = w1l1.ToString().ToLower();
                    var w2l1_final = w2l1.ToString().ToLower();

                    // reset the case of each word with the case of the other word (both are lower, we just need upper if needed)
                    if (w2l1_up) w1l1_final = w1l1_final.ToUpper();
                    if (w1l1_up) w2l1_final = w2l1_final.ToUpper();

                    // re-assemble the two words with the first letter of the other word (by substring the rest instead the first)
                    w1 = w2l1_final + w1.Substring(1);
                    w2 = w1l1_final + w2.Substring(1);

                    // restore the new calculated words back into the list (exchanges the list content)
                    wordList[wordNrA] = w1;
                    wordList[wordNrB] = w2;
                }

                // output the resulting words (concat the list string with spaces)
                var resultingScentence = string.Join(" ", wordList);
                Console.WriteLine(resultingScentence);

                if (!askUser) break;
            }
            return result;
        }
    }
}