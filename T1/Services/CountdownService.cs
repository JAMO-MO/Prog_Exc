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

        private bool checkValue()
        {
            if (cntdwn > 0)
            {
                return true;
            } else
            {
                Console.WriteLine("countdown abgelaufen");
                return false;
            }
        }

        public void StartCountdown()
        {
            readValue();
            while (checkValue())
            {
                Console.WriteLine(cntdwn);
                cntdwn--;
            }
        }
    }
}
