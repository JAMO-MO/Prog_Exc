using System;
using System.Collections.Generic;
using System.Text;

namespace T6_Countdown.services
{
    internal class CountdownService
    {
        public void StartCountdown(int seconds)
        {
            for (int i = seconds; i >= 0; i--)
            {
                Console.WriteLine(i);
                System.Threading.Thread.Sleep(1000); // Wait for 1 second
            }
            Console.WriteLine("Countdown finished!");
        }
    }
}
