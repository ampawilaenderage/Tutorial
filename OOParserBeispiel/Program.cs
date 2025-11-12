namespace OOParserBeispiel
{
    internal class Program
    {
        static void Main(string[] args)
        {
            SimpleDoubleParser parser = new SimpleDoubleParser();
            var input = "1";
            var result=parser.Accept(input);
            Console.WriteLine($"{input} ist akzeptiert: {result}");

            input = "1.2";
            result=parser.Accept(input);
            Console.WriteLine($"{input} ist akzeptiert: {result}");

            input = "-2.45675";
            result = parser.Accept(input);
            Console.WriteLine($"{input} ist akzeptiert: {result}");

            input = "++2";
            result = parser.Accept(input);
            Console.WriteLine($"{input} ist akzeptiert: {result}");

            input = "-1.234x33";
            result = parser.Accept(input);
            Console.WriteLine($"{input} ist akzeptiert: {result}");

            input = "";
            result = parser.Accept(input);
            Console.WriteLine($"'{input}' ist akzeptiert: {result}");

            while (true)
            {
                Console.Write("Geben sie eine Testzahl ein (x zum beenden): ");
                input = Console.ReadLine()??"";
                if (input.ToLower() == "x") break;

                result = parser.Accept(input);
                Console.WriteLine($"'{input}' ist akzeptiert: {result}");
            }

        }
    }
}
