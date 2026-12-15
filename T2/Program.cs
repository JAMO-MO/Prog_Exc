
using T2.Services;

// ---------- Service Instances ----------
AlgorithmTestService algorithmTestService = new AlgorithmTestService();

// ---------- Test Instances ----------

// ---------- Quick Menu ----------
Console.WriteLine("--- Select a project ---");
Console.WriteLine("Task [2] Algorythm Test");
Console.WriteLine("Task [3] Schaltjahr");
Console.WriteLine("Task [4] Rechnung");
Console.WriteLine("Task [5] Zeichenketten");
Console.WriteLine("Task [6] Parkplatzfinder");
Console.Write("Enter project name or number: ");
string project = (Console.ReadLine() ?? "").Trim().ToLower();

switch (project)
{
    case "2":
        algorithmTestService.startAlgorithmTest();
        break;
    case "3":
        Console.WriteLine("Coming soon...");
        break;
    case "4":
        Console.WriteLine("Coming soon...");
        break;
    case "5":
        Console.WriteLine("Coming soon...");
        break;
    case "6":
        Console.WriteLine("Coming soon...");
        break;
    default:
        Console.WriteLine("Invalid project.");
        break;
}
