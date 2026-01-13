using System;

public class PrintJob
{
    private int jobId;
    public string DocumentName { get; private set; }

    public PrintJob(int jobId, string documentName)
    {
        this.jobId = jobId;
        DocumentName = documentName;
    }

    public void Print()
    {
        Console.WriteLine("Drukowanie dokumentu: " + DocumentName);
    }
}
