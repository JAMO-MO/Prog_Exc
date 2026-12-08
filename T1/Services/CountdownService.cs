using System;
using System.Collections.Generic;
using System.Text;

namespace T1.Services
{
    internal class CountdownService
    {
        // ---------- User Input Metods ----------
        public int ReadStartValue()
        {
            Console.WriteLine("Pleas enter start value for countdown: ");
            return Convert.ToInt32(Console.ReadLine());
        }


        // ---------- Logic Methods ----------
        public bool IsValid (int cntdwn)
        {
            return cntdwn > 0;
        }

        // Actual Countdown logic, seperated because of testing reasons
        public int CountDown(int cntdwn)
        {
            // do while loop
            do
            {
                // Countdown Output + Countdown - 1
                Console.WriteLine("Countdown: " + cntdwn);
                cntdwn -= 1;
                // Loop Condition
            } while (cntdwn > 0);

            // Returns the end value of the countdown loop (should always be 0)
            return cntdwn;
        }

        // Countdown + Validation + User-Input
        public void StartCountdown()
        {
            // User input
            int cntdwn = ReadStartValue();

            // Validation
            if (IsValid(cntdwn))
            {
                // Countdown loop + Countdwon Output per loop
                CountDown(cntdwn);
                Console.WriteLine("Countdown abgelaufen!");
            }
            else
            {
                // If User-Input is invalid
                Console.WriteLine("Ungültiger Countdown");
            }
        }
    }
}
