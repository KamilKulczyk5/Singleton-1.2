class Program
{


    static void Main()
    {
        PrintBuffer buffer = PrintBuffer.GetInstance();

        buffer.AddJob(new PrintJob(1, "Raport.pdf"));
        buffer.AddJob(new PrintJob(2, "Faktura.docx"));

        PrintJob job;
        while ((job = buffer.GetNextJob()) != null)
        {
            job.Print();
        }
    }
}

