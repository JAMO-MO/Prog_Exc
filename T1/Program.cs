
using T1.Services;
using T1.Tests;

// ---------- Service Instances ----------
CountdownService countdownService = new CountdownService();
NumberGuesserService numberGuesserService = new NumberGuesserService();
LicenceCalculatorService licenceService = new LicenceCalculatorService();

// ---------- Test Instances ----------
CountdownTests countdownTests = new CountdownTests();

// ---------- Quick Menu ----------
Console.WriteLine("--- Select a project ---");
Console.WriteLine("[1] Countdown");
Console.WriteLine("[2] NumberGuesser");
Console.WriteLine("[3] NumberGuesserExtended");
Console.WriteLine("[4] LicenceCalculator");
Console.WriteLine("[5] Tests");
Console.Write("Enter project name or number: ");
string project = (Console.ReadLine() ?? "").Trim().ToLower();

switch (project)
{
    case "countdown":
    case "1": 
        countdownService.StartCountdown(); 
        break;
    case "numberguesser": 
    case "2":
        numberGuesserService.StartNumberGuesser(); 
        break;
    case "licencecalculator":
    case "4":
        licenceService.StartLicenceCalculator(); 
        break;
    default: 
        Console.WriteLine("Invalid project name."); 
        break;
    case "tests":
    case "5":
        countdownTests.RunCountdownTests();
        break;
}

