using System;
using System.IO;
using T1.Services;

namespace T1.Tests
{
    internal class CountdownTests
    {
        public void RunCountdownTests()
        {
            CountdownService countdownService = new CountdownService();
            int result;

            Console.WriteLine("--- CountdownService Tests ---");

            // Validation Tests
            Console.WriteLine();
            Console.WriteLine("Validation Tests");
            Console.WriteLine("IsValid(3)    expected: True    received: " + countdownService.IsValid(3));
            Console.WriteLine("IsValid(1)    expected: True    received: " + countdownService.IsValid(1));
            Console.WriteLine("IsValid(0)    expected: False   received: " + countdownService.IsValid(0));
            Console.WriteLine("IsValid(-5)   expected: False   received: " + countdownService.IsValid(-5));

            // Countdown Tests
            Console.WriteLine();
            Console.WriteLine("Test: CountDown(3)");
            result = countdownService.CountDown(3);
            Console.WriteLine("expected: 0   received: " + result);

            Console.WriteLine();
            Console.WriteLine("Test: CountDown(1)");
            result = countdownService.CountDown(1);
            Console.WriteLine("expected: 0   received: " + result);

            Console.WriteLine();
            Console.WriteLine("Test: CountDown(5)");
            result = countdownService.CountDown(5);
            Console.WriteLine("expected: 0   received: " + result);
        }
    }
}