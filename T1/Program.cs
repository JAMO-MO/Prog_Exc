
using T1.Services;
using T1.Tests;

// ---------- Service Instances ----------
CountdownService countdownService = new CountdownService();
NumberGuesserService numberGuesserService = new NumberGuesserService();
NumberGuesserServiceExtended numberGuesserServiceExtended = new NumberGuesserServiceExtended();
LicenceCalculatorService licenceService = new LicenceCalculatorService();
DatatypeService datatypeService = new DatatypeService();

// ---------- Test Instances ----------

// ---------- Quick Menu ----------
Console.WriteLine("--- Select a project ---");
Console.WriteLine("Task [2] Datatypes, Operators and Expressions");
Console.WriteLine("Task [6] Countdown");
Console.WriteLine("Task [7] NumberGuesser");
Console.WriteLine("Task [8] NumberGuesserExtended");
Console.WriteLine("Task [9] LicenceCalculator");
Console.Write("Enter project name or number: ");
string project = (Console.ReadLine() ?? "").Trim().ToLower();

switch (project)
{
    case "2":
        datatypeService.startDatatype();
        break;
    case "countdown":
    case "6": 
        countdownService.StartCountdown(); 
        break;
    case "numberguesser": 
    case "7":
        numberGuesserService.StartNumberGuesser(); 
        break;
    case "numberguesserextended":
    case "8":
        numberGuesserServiceExtended.StartNumberGuesserExtended();
        break;
    case "licencecalculator":
    case "9":
        licenceService.StartLicenceCalculator(); 
        break;
    default: 
        Console.WriteLine("Invalid project name."); 
        break;
}
