// POS Cheat Sheet Other

//ENUM -> LISTE

List<string> namen = Enum.GetNames(typeof(Attraktionstyp)).ToList();
// → ["Schiessbude", "GoKart", "Riesenrad", "Geisterbahn"]

List<Attraktionstyp> werte = Enum.GetValues(typeof(Attraktionstyp))
                                 .Cast<Attraktionstyp>()
                                 .ToList();
// → [Attraktionstyp.Schiessbude, Attraktionstyp.GoKart, …]


Queue<string> queue = new();
queue.Enqueue("A");

// Erstes Element auslesen (ohne löschen)
string first = queue.Peek();

// Erstes Element entfernen
string removed = queue.Dequeue();

//queue wird mit ObservableCollection angezeigt
private readonly Queue<Person> _warteQueue = new();
public ObservableCollection<Person> AnzeigeQueue { get; } = new();

//Beispielfunktionen um Queue und Collection für UI zu syncen

public void Enqueue(Person p)
    {
        _warteQueue.Enqueue(p);

        // UI sichtbar machen
        Application.Current.Dispatcher.Invoke(() => AnzeigeQueue.Add(p));
    }

public Person Dequeue()
    {
        if (_warteQueue.Count == 0) return null;

        var p = _warteQueue.Dequeue();

        // auch aus der UI-Liste entfernen
        Application.Current.Dispatcher.Invoke(() => AnzeigeQueue.Remove(p));

        return p;
    }
	
// Vererbung von Klassen

// Basisklasse
public class Attraktion
{
    public string Name { get; set; }
    public double Preis { get; set; }

    public void Start() => Console.WriteLine($"{Name} startet!");
    public virtual void Info() => Console.WriteLine($"Attraktion: {Name}, Preis: {Preis}€");
}

// Erbt alles von Attraktion
public class Schiessbude : Attraktion
{
    public int Ziele { get; set; }

    // eigene Methode
    public void Nachladen() => Console.WriteLine("Nachgeladen!");

    // überschreibt Verhalten
    public override void Info() =>
        Console.WriteLine($"Schießbude '{Name}' mit {Ziele} Zielen, Preis: {Preis}€");
}

public class GoKart : Attraktion
{
    public int Geschwindigkeit { get; set; }

    public override void Info() =>
        Console.WriteLine($"Go-Kart '{Name}' fährt {Geschwindigkeit} km/h, Preis: {Preis}€");
}

//VERWENDUNG

Attraktion a1 = new Schiessbude { Name = "Treffsicher", Preis = 3.5, Ziele = 10 };
Attraktion a2 = new GoKart { Name = "SpeedRacer", Preis = 5.0, Geschwindigkeit = 40 };

a1.Info();   // → Schießbude 'Treffsicher' ...
a2.Info();   // → Go-Kart 'SpeedRacer' ...

// beide verhalten sich wie Attraktion (Polymorphie)
List<Attraktion> park = new() { a1, a2 };
foreach (var attr in park)
    attr.Start();
