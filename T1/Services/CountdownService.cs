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
            Console.WriteLine("Enter start value for contdown: ");
            return Convert.ToInt32(Console.ReadLine());
        }


        // ---------- Logic Methods ----------
        public bool IsValid(int cntdown)
        {
            return cntdown > 0;
        }

        public void StartCountdown()
        {
            int cntdwn = ReadStartValue();

            if (IsValid(cntdwn))
            {
                do
                {
                    Console.WriteLine("Countdown: " + cntdwn);
                    cntdwn -= 1;
                } while (cntdwn > 0);

                Console.WriteLine("Countdown: " + cntdwn);
                Console.WriteLine("Countdown finished!");
            }
            else
            {
                Console.WriteLine("Invalid Countdown!");
            }
        }
    }
}

