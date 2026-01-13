using System;
using System.Collections.Generic;


public class PrintBuffer
{
    private static PrintBuffer instance;
    private Queue<PrintJob> queue;

    // Prywatny konstruktor
    private PrintBuffer()
    {
        queue = new Queue<PrintJob>();
    }

    // Metoda zwracająca jedyną instancję klasy
    public static PrintBuffer GetInstance()
    {
        if (instance == null)
        {
            instance = new PrintBuffer();
        }
        return instance;
    }

    // Dodanie zadania do bufora
    public void AddJob(PrintJob job)
    {
        queue.Enqueue(job);
        Console.WriteLine("Dodano zadanie: " + job.DocumentName);
    }

    // Pobranie kolejnego zadania z bufora
    public PrintJob GetNextJob()
    {
        if (queue.Count > 0)
        {
            return queue.Dequeue();
        }
        return null;
    }
}
