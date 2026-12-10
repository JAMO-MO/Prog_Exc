using System;
using System.Collections.Generic;
using System.Text;

namespace T1.Services

    // der Code startet in startCountdown(), wo zunächste eine Zahl mit readValue() abgefragt wird.
    // Ist diese ungültig oder unter 0, wird ein Fehler geworfen und die Eingabe neu aufgerufen.
    // In checkValie wird geprüft, ob die Zahl noch über 0 ist und in dem Falle true zurückgegeben,
    // wo anschließend die Variable cntdwn um einen Wert verringert wird.
    // Hat cntdwn den wert 0 erreicht, wird "Countdown abgelaufen" zurückgegeben und das Programm beendet.

{
    internal class CountdownService
    {
        private int cntdwn;

        // ---------- User Input Metods ----------
        public int ReadStartValue()
        {
            Console.WriteLine("Pleas enter start value for countdown: ");
            return Convert.ToInt32(Console.ReadLine());
        }


        private void readValue()
        {
            Console.WriteLine("Gib eine Zahl ein.");
            try
            {
                cntdwn = Convert.ToInt32(Console.ReadLine());
            } catch
            {
                Console.WriteLine("gib eine positive Zahl an.");
                readValue();
            }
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
