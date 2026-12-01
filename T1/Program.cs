using T1.services;
using T1.Services;

// ---------- Service Instances ----------
CountdownService countdownService = new CountdownService();
NumberGuesserService numberGuesserService = new NumberGuesserService();
LicenceCalculatorService licenceService = new LicenceCalculatorService();

// ---------- Quick Menu ----------
Console.WriteLine("Enter the project you want to run");
Console.Write("(Countdown, NumberGuesser, NumberGuesserExtended, LicenceCalculator): ");
string project = (Console.ReadLine() ?? "").Trim().ToLower();

switch (project)
{
    case "countdown": 
        countdownService.StartCountdown(); 
        break;
    case "numberguesser": 
        numberGuesserService.StartNumberGuesser(); 
        break;
    case "licencecalculator": 
        licenceService.StartLicenceCalculator(); 
        break;
    default: 
        Console.WriteLine("Invalid project name."); 
        break;
}

