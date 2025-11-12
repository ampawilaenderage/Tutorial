using System;

public class Program
{
    public static void Main()
    {
        var fmt = "dd.MM.yyyy";

        Console.WriteLine($"Heut ist {DateTime.Now.ToString(fmt)}");
        var pArr = new Person[3];
        pArr[0] = new Person("Hans", 25, 9, 2025);

        var d = DateTime.Parse("21.3.1986");
        pArr[1] = new Person("Klaus", d); 
        pArr[2] = new Person("Fritz Zipfel", "24.12.1955");

        foreach (Person p in pArr)
        {
            Console.WriteLine($"Name: {p.Name} hat Geburtstag am {p.BirthDay.ToString(fmt)} ({p.Age} Jahre alt)");
        }

        // class Person -> 2 Attribs -> string, DateTime -> so. und jetzt nutz ich "den Framework-Voodoo"... -> Alter ist eine Get-only property. ja. so will ich das...


    }
}