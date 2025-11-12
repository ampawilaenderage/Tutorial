
using System.Xml.Linq;

internal class Person
{
    private string _name;
    public string Name 
    {  
        get 
        { 
            return this._name; 
        }
        private set
        {
            this._name = value;
        }
    }
    // private string Name { get; private set }
    public DateTime BirthDay { get; private set; }

    /// <summary>
    /// Get current Age in Years.
    /// </summary>
    public int Age
    {
        get
        {
            var now = DateTime.Now;
            var bd = this.BirthDay;

            int result = now.Year - bd.Year;
            // todo: hilfe. wer hat hier die korrekte Antwort!? oder ist das echt so... 
            double totalDays = (now - bd).TotalDays;
            result = (int)(totalDays / 365.2425);

            // Sicherstellen, dass das Alter nie negativ wird
            return Math.Max(0, result);
        }
    }

    public Person(string name, int day, int month, int year)
    {
        this.init(name, new DateTime(year, month, day));
    }

    public Person(string name, DateTime dt)
    {
        this.init(name, dt);
    }

    public Person(string name, string dtStr)
    {
        DateTime dt;
        if (!DateTime.TryParse(dtStr, out dt))
        {
            throw new ArgumentException("Person: Cant parse dtStr");
        }
        this.init(name, dt);
    }

    private void init(string name, DateTime dt)
    {
        this.Name = name;
        this.BirthDay = dt;
    }
}