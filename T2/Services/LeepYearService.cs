using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Text;

namespace T2.Services
{
    internal class LeepYearService
    {
        public void StartLeapYear()
        {
            Console.WriteLine("---Leapyear-Check---");
            Console.Write("Insert the Year you want to check: ");
            int year = Convert.ToInt32(Console.ReadLine());

            if (year % 400 == 0)
            {
                Console.WriteLine("Es ist ein Schaltjahr!");
            }
            else if (year % 100 == 0)
            {
                Console.WriteLine("Es ist KEIN Schaltjahr!");
            }
            else if (year % 4 == 0)
            {
                Console.WriteLine("Es ist ein Schaltjahr!");
            }
            else { Console.WriteLine("Es ist KEIN Schaltjahr!"); }
        }
    }
}
