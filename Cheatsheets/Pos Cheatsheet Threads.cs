//Pos Cheat Sheet - Threads

//Man Braucht einen Dispatcher (Zugriff auf den UI-Thread), 
//wenn man im UI etwas von einem Thread aus ändern will

Dispatcher.Invoke(...) ⇒ führt den Code synchron im UI-Thread aus (wartet, bis fertig).
Dispatcher.BeginInvoke(...) ⇒ führt ihn asynchron aus (stellt ihn hinten an, läuft weiter).

//Bsp wie man ihn nutzen kann:

Application.Current.Dispatcher.BeginInvoke(() =>
{
    textInTextBox = "Hallo Sigma";
    BackGroundColor = Brushes.Aqua;
});


// Thread Mechaniken

//Nur ein Thread darf den Codeblock gleichzeitig betreten.
//Alle anderen Threads warten automatisch.
private readonly object locker = new object();
lock (locker)
{
    // Nur ein Thread darf hier gleichzeitig rein
    CriticalSection();
}

Monitor.Wait(locker);

//Gibt das Lock frei.
//Setzt den Thread in den Schlaf (Warteschlange).
//Thread wacht nur auf, wenn Pulse oder PulseAll gerufen wird.
//Muss innerhalb eines lock(locker) stehen.

lock (locker)
{
    while (!condition)  // Warten, bis die Bedingung erfüllt ist
    {
        Monitor.Wait(locker);  // gibt Lock frei & schläft
    }
    // läuft weiter, sobald condition == true
}

Monitor.Pulse(locker);

//Weckt einen wartenden Thread auf.
//Funktioniert nur, wenn du aktuell das gleiche Lock hältst.

lock (locker)
{
    condition = true;
    Monitor.Pulse(locker);  // weckt EINEN Wartenden
}

Monitor.PulseAll(locker);

//Weckt alle wartenden Threads.
//Sie kämpfen dann um das Lock – nur einer kommt zuerst rein.
//Auch hier: Nur im Besitz des gleichen Locks erlaubt.

lock (locker)
{
    condition = true; //eine condition die der andere Thread braucht um anzufangen
    Monitor.PulseAll(locker);  // weckt ALLE Wartenden
}

// ThreadPool (Sredpool) nicht Deadpool!

// Ohne Threadpool:

for (int i = 0; i < 10; i++)
{
    new Thread(() => Console.WriteLine($"Thread {i}")).Start();
}

//mit Threadpool

for (int i = 0; i < 10; i++)
{
    ThreadPool.QueueUserWorkItem(_ =>
    {
        Console.WriteLine($"ThreadPool-Thread {i}");
    });
}

// Semaphoren
//Ein Zähl-Sperrmechanismus, der eine begrenzte Anzahl Threads gleichzeitig in einen kritischen Bereich lässt.
//🔹 Beispiel: 3 Parkplätze, 10 Autos → nur 3 dürfen rein, 7 warten.


//Wichtige Methoden
Wait() oder WaitAsync()	//versucht, Platz zu bekommen (blockiert wenn keiner frei)
Release()				//gibt einen Platz wieder frei
CurrentCount			//zeigt aktuelle freie Plätze

SemaphoreSlim semaphore = new SemaphoreSlim(3, 3); // 3 erlaubte Threads gleichzeitig

public void Worker(int id)
{
    semaphore.Wait(); // Blockiert, falls alle 3 Plätze belegt
    Console.WriteLine($"Thread {id} betritt");
    Thread.Sleep(1000); // Arbeit simulieren
    Console.WriteLine($"Thread {id} verlässt");
    semaphore.Release(); // Platz freigeben
}

for (int i = 0; i < 10; i++)
{
    new Thread(() => Worker(i)).Start();
}

// Barriers
//	Eine Barrier ist ein Synchronisationspunkt für Threads:
//	Alle Threads warten, bis alle Teilnehmer angekommen sind – 
//	dann starten alle gleichzeitig weiter.

SignalAndWait()		//Meldet Ankunft + wartet, bis alle da sind
Reset()				//Setzt Barrier komplett zurück

//AddParticipant()	Fügt einen neuen Thread hinzu
//RemoveParticipant()	Entfernt einen Thread aus der Barrier
//CurrentPhaseNumber	Gibt an, in welcher „Runde“ du bist

Barrier barrier = new Barrier(4, _ => // Barrier muss im Konstruktor der Klasse definiert werden
{
    // Post-Phase: läuft EINMAL, wenn alle 4 da sind
    Console.WriteLine("Alle 4 bereit → Aktion startet!");
});


// Manualresetevents für Semaphoren

//🔍 Zweck
//Ein Signal zwischen Threads: Einer sagt „fertig / los jetzt“,
//andere warten, bis dieses Signal gesetzt ist.

//Zustand 		Methode		Bedeutung

//🔴 Rot		Reset()		Threads müssen warten
//🟢 Grün		Set()		Alle wartenden Threads dürfen weiterlaufen
//🚗 Warten		Wait()		Blockiert, bis Ampel grün wird


//Konstruktor
ManualResetEventSlim signal = new(false); // Start: Rot
ManualResetEventSlim signal = new(true);  // Start: Grün


// Anwendebeispiel
ManualResetEventSlim goSignal = new(false);

// Arbeiter-Thread
new Thread(() =>
{
    Console.WriteLine("Warte auf Freigabe...");
    goSignal.Wait(); // blockiert hier
    Console.WriteLine("Los geht’s!");
}).Start();

// Hauptthread
Thread.Sleep(2000);
goSignal.Set(); // Ampel auf Grün -> alle Wartenden laufen weiter


goSignal.Reset(); // wieder auf Rot setzen
// Jetzt müssen Threads erneut warten, bis wieder Set() aufgerufen wird
