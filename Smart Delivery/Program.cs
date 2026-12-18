using System;
using System.Text;
using SmartDelivery;

class Program
{
    static void Main()
    {
        Console.WriteLine("##########################################");
        Console.WriteLine("PART A: Previous Homework (Strings, Control Flow, Loops)");
        Console.WriteLine("##########################################");
        RunPreviousHomework();

        Console.WriteLine();
        Console.WriteLine("##########################################");
        Console.WriteLine("PART B: Assignment 03 - Smart Delivery Management System");
        Console.WriteLine("##########################################");
        RunAssignment03();
        Console.WriteLine();
        Console.WriteLine("##########################################");
        Console.WriteLine("PART C: Assignment 04 - Abstraction & Interfaces");
        Console.WriteLine("##########################################");

        Console.ReadKey();
    }

    static void RunAssignment04()
    {
        // a, b, c
        StandardShipment standard = new StandardShipment("SH001", "Laptop", 3, 80, "10 Nile St", "Cairo");
        ExpressShipment express = new ExpressShipment("SH002", "Mobile Phone", 2, 60, 30, "5 Tahrir Sq", "Giza");
        InternationalShipment international = new InternationalShipment("SH003", "Television", 8, 120, "Germany", 100, "Hauptstrasse 1", "Berlin");

        // d. Add all shipments
        DeliveryCenter center = new DeliveryCenter();
        center.Driver = new Driver(1, "Ahmed Mohamed", "01000000000");
        center.AddShipment(standard);
        center.AddShipment(express);
        center.AddShipment(international);

        // e. Print all shipment details
        center.PrintAllShipments();

        // f. Tracking status of every shipment
        Console.WriteLine("Tracking Status");
        center.PrintTrackingStatuses();
        Console.WriteLine("==========================================");

        // g. Insurance cost of every shipment
        Console.WriteLine("Insurance");
        for (int i = 0; i < center.Count; i++)
        {
            if (center[i] is IInsurable insurable)
                DeliveryReport.PrintInsurance(insurable);
        }
        Console.WriteLine("==========================================");

        // h. ITrackable[] array
        Console.WriteLine("ITrackable[] Array");
        ITrackable[] trackables = { standard, express, international };
        foreach (ITrackable t in trackables)
        {
            DeliveryReport.PrintShipment(t);
        }
        Console.WriteLine("==========================================");

        // i. IInsurable[] array
        Console.WriteLine("IInsurable[] Array");
        IInsurable[] insurables = { standard, express, international };
        foreach (IInsurable ins in insurables)
        {
            DeliveryReport.PrintInsurance(ins);
        }
        Console.WriteLine("==========================================");

        Console.WriteLine("Interface Polymorphism Demonstrated Successfully.");

        // Shipment s = new Shipment(...);   // ERROR: cannot create an instance of an abstract class
    }

    // Previous homework, kept exactly as submitted
    static void RunPreviousHomework()
    {
        Console.WriteLine("--- Q1 ---");
        string title = "clean code";
        string upperTitle = title.ToUpper();
        Console.WriteLine(title);
        Console.WriteLine(upperTitle);

        Console.WriteLine("--- Q2 ---");
        string s1 = "Clean Code";
        string s2 = "Clean Code";
        Console.WriteLine(ReferenceEquals(s1, s2));

        Console.WriteLine("--- Q3 ---");
        StringBuilder sb = new StringBuilder();
        sb.Append("Book List");
        sb.Append(" - Updated");
        Console.WriteLine(sb.ToString());

        Console.WriteLine("--- Q4 ---");
        sb.Replace("Book List", "Library");
        Console.WriteLine(sb.ToString());

        Console.WriteLine("--- Q5 ---");
        string bookTitle = "Clean Code";
        int pages = 464;
        string sentence1 = "Book: " + bookTitle + ", Pages: " + pages;
        Console.WriteLine(sentence1);

        Console.WriteLine("--- Q6 ---");
        string sentence2 = $"Book: {bookTitle}, Pages: {pages}";
        Console.WriteLine(sentence2);

        Console.WriteLine("--- Q7 ---");
        string sentence3 = string.Format("Book: {0}, Pages: {1}", bookTitle, pages);
        Console.WriteLine(sentence3);

        Console.WriteLine("--- Q8 ---");
        if (pages > 300)
            Console.WriteLine("Long Book");
        else
            Console.WriteLine("Short Book");

        Console.WriteLine("--- Q9 ---");
        bool isAvailable = true;
        if (pages > 300 && isAvailable)
            Console.WriteLine("You can borrow this book");

        Console.WriteLine("--- Q10 ---");
        string t = "Refactoring";
        switch (t)
        {
            case "Clean Code":
                Console.WriteLine("Great choice!");
                break;
            case "Refactoring":
                Console.WriteLine("Nice pick!");
                break;
            default:
                Console.WriteLine("Never heard of it");
                break;
        }

        Console.WriteLine("--- Q11 ---");
        string sizeLabel = pages > 300 ? "Long Book" : "Short Book";
        Console.WriteLine(sizeLabel);

        Console.WriteLine("--- Q12 ---");
        string[] books = { "Clean Code", "The Pragmatic Programmer", "Refactoring" };
        for (int i = 0; i < books.Length; i++)
        {
            Console.WriteLine($"{i + 1}. {books[i]}");
        }

        Console.WriteLine("--- Q13 ---");
        int index = 0;
        while (index < books.Length)
        {
            Console.WriteLine(books[index]);
            index++;
        }

        Console.WriteLine("--- Q14 ---");
        int count = 0;
        do
        {
            Console.WriteLine("Checking book...");
            count++;
        } while (count < 3);

        Console.WriteLine("--- Q15 ---");
        foreach (string book in books)
        {
            Console.WriteLine(book);
        }

        Console.WriteLine("--- Q16 ---");
        foreach (string book in books)
        {
            if (book == "Refactoring")
                break;
            Console.WriteLine(book);
        }

        Console.WriteLine("--- Q17 ---");
        foreach (string book in books)
        {
            if (book == "The Pragmatic Programmer")
                continue;
            Console.WriteLine(book);
        }

        Console.WriteLine("--- Q18 ---");
        PrintFirstBook(books);
        PrintFirstBook(new string[0]);
    }

    static void PrintFirstBook(string[] books)
    {
        if (books.Length == 0)
            return;

        Console.WriteLine(books[0]);
    }

    // Assignment 03: Main() checklist (a to l)
    static void RunAssignment03()
    {
        // a. Driver
        Driver driver = new Driver(1, "Ahmed Mohamed", "01000000000");

        // b. DeliveryCenter
        DeliveryCenter center = new DeliveryCenter();

        // c. Assign Driver
        center.Driver = driver;

        // d, e, f. Shipments
        StandardShipment standard = new StandardShipment("SH001", "Laptop", 3, 80, "10 Nile St", "Cairo");
        ExpressShipment express = new ExpressShipment("SH002", "Mobile Phone", 2, 60, 30, "5 Tahrir Sq", "Giza");
        InternationalShipment international = new InternationalShipment("SH003", "Television", 8, 120, "Germany", 100, "Hauptstrasse 1", "Berlin");

        // g. Add all
        center.AddShipment(standard);
        center.AddShipment(express);
        center.AddShipment(international);

        // h. PrintAllShipments
        center.PrintAllShipments();

        // i. DeliveryHelper
        Console.WriteLine();
        Console.WriteLine("Printing Using DeliveryHelper...");
        Console.WriteLine();
        DeliveryHelper.PrintShipmentDetails(standard);
        Console.WriteLine();
        DeliveryHelper.PrintShipmentDetails(express);
        Console.WriteLine();
        DeliveryHelper.PrintShipmentDetails(international);
        Console.WriteLine();
        Console.WriteLine("==========================================");

        // j. UpdateWeight (both versions)
        Console.WriteLine();
        Console.WriteLine("Updating Weight...");
        Console.WriteLine();
        Console.WriteLine($"Original Weight : {standard.Weight} KG");
        standard.UpdateWeight(5);
        Console.WriteLine($"Updated Weight : {standard.Weight} KG");
        standard.UpdateWeight(5, 0.5m);
        Console.WriteLine($"Updated Weight After Packing : {standard.Weight} KG");
        Console.WriteLine();
        Console.WriteLine("==========================================");

        // k. Shipment[] mixed types
        Console.WriteLine();
        Console.WriteLine("Printing Using Shipment[]...");
        Shipment[] shipments = { standard, express, international };
        foreach (Shipment s in shipments)
        {
            Console.WriteLine();
            s.PrintShipment();
        }
        Console.WriteLine();
        Console.WriteLine("==========================================");

        // l. Sealed class and sealed method
        Console.WriteLine();
        Console.WriteLine("Sealed Class & Sealed Method Demo...");
        Console.WriteLine();

        CompletedShipment completed = new CompletedShipment("SH004", "Books", 1, 40, "3 Zamalek St", "Cairo");
        completed.PrintShipment();
        // class FinalShipment : CompletedShipment { }   // ERROR: sealed class

        Console.WriteLine();
        PriorityInternationalShipment priority = new PriorityInternationalShipment(
            "SH005", "Documents", 1, 150, "France", 50, "1 Rue de Rivoli", "Paris");
        priority.GenerateCustomsReport();
        // class SuperPriority : PriorityInternationalShipment
        // { public override void GenerateCustomsReport() { } }   // ERROR: sealed method
    }


}