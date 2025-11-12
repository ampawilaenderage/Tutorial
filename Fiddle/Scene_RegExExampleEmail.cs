using System.Text.RegularExpressions;

namespace Fiddle
{
    // Klasse -> kapsel
    // I ST : -> ablgeleitet von
    // H AT : -> besitzt (felder/properties/attributes) -> ATTRIBUTE
    // K ANN: -> das sind die "methoden" die zur Verfügung gestellt werden.
    public class Scene_RegExExampleEmail
    {
        /// <summary>
        /// default constructor
        /// </summary>
        public Scene_RegExExampleEmail()
        {
        }

        /// <summary>
        /// let the scene just run - nevertheless what this means
        /// </summary>
        public static int RunEmailTester()
        {
            int result = 0;

            var pattern = @"([a-zA-Z0-9_\-\.]+)@((\[[0-9]{1,3}\.[0-9]{1,3}\.[0-9]{1,3}\.)|(([a-zA-Z0-9\-]+\.)+))([a-zA-Z]{2,4}|[0-9]{1,3})";
            //todo: könnte mal jemand hier mit mir besprechen ob das jetzt so kunst ist oder weg kann!
            while (true)
            {
                Console.Write("Email tester (x für Ende): ");
                var userInput = Console.ReadLine()??"";
                if (userInput.Trim().ToLower().Contains("x")) break;
                var matches = Regex.Matches(userInput, pattern);

                // if we not have a match, no email is in the source ... lets check the count!
                // todo: scheisse - ich hab nix besseres gefunden bin tot unglücklich!
                if (matches.Count == 0)
                {
                    Console.WriteLine("I detected NO email at all...");
                    result = -1;
                }
                else
                {
                    // we have at least one count - lets show the detected email line by line...
                    result = matches.Count;
                    foreach (Match match in matches)
                    {
                        var mail = match.Value;
                        //var obf = Regex.Replace(mail, @"@", "(at)");
                        var obf = mail.Replace("@", "(at)");
                        Console.WriteLine($"Thanks i detected the email: {match.Value} (obfusc: {obf})");
                    }
                }
            }

            return result;
        }

    }
}