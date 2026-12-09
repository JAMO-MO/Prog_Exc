
using T1.Services;
using T1.Tests;

// ---------- Service Instances ----------
CountdownService countdownService = new CountdownService();
NumberGuesserService numberGuesserService = new NumberGuesserService();
LicenceCalculatorService licenceService = new LicenceCalculatorService();
DatatypeService datatypeService = new DatatypeService();

// ---------- Test Instances ----------
CountdownTests countdownTests = new CountdownTests();

// ---------- Quick Menu ----------
Console.WriteLine("--- Select a project ---");
Console.WriteLine("Task [2] Datatypes, Operators and Expressions");
Console.WriteLine("Task [6] Countdown");
Console.WriteLine("Task [7] and [8] NumberGuesser");
Console.WriteLine("Task [9] LicenceCalculator");
Console.WriteLine("Task [10] Tests");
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
    case "licencecalculator":
    case "9":
        licenceService.StartLicenceCalculator(); 
        break;
    default: 
        Console.WriteLine("Invalid project name."); 
        break;
    case "tests":
    case "10":
        countdownTests.RunCountdownTests();
        break;
}

