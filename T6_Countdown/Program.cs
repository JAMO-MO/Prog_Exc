using T6_Countdown.services;

Console.WriteLine("Hello, World!");

CountdownService countdownService = new CountdownService();

countdownService.StartCountdown(5); // Start a countdown from 5 seconds