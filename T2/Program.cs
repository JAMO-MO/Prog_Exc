
using T2.Services;
using T2.Tests;

// ---------- Service Instances ----------
AlgorithmTestService algorithmTestService = new AlgorithmTestService();
InvoiceService invoiceService = new InvoiceService();
LeepYearService leepYearService = new LeepYearService();
ParkingService parkingService = new ParkingService();
StringSplitService stringSplitService = new StringSplitService();

// ---------- Quick Menu ----------
Console.WriteLine("--- Select a project ---");
Console.WriteLine("Task [2] Algorythmtest");
Console.WriteLine("Task [3] Leepyear");
Console.WriteLine("Task [4] Invoice");
Console.WriteLine("Task [5] Stringsplitting");
Console.WriteLine("Task [6] Parking");
Console.Write("Enter project name or number: ");
string project = (Console.ReadLine() ?? "").Trim().ToLower();

switch (project)
{
    case "algorithmtest":
    case "2":
        algorithmTestService.StartAlgorithmTest();
        break;
    case "leepyear":
    case "3":
        leepYearService.StartLeapYear();
        break;
    case "invoice":
    case "4":
        invoiceService.StartInvoice();
        break;
    case "stringsplitting":
    case "5":
        Console.WriteLine();
        Environment.ExitCode = new StringSeparationTest().Run() ? 0 : 1;
        break;
    case "parking":
    case "6":
        parkingService.StartParkingService();
        break;
    default:
        Console.WriteLine("Invalid project.");
        break;
}
