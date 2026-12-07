using System;
using System.Collections.Generic;
using System.Dynamic;
using System.Security.Cryptography;
using System.Text;

namespace T1.Services
{
    internal class NumberGuesserService
    {
        public void StartNumberGuesser()
        {
            int min = requestNumber("min");
            int max = requestNumber("max");
            int ratezahl = Random.Shared.Next(min, max++);
            int eingabe = requestNumber("geratene");
            while (eingabe != ratezahl)
            {
                if(eingabe < ratezahl)
                {
                    Console.WriteLine("zu klein");
                } else
                {
                    Console.WriteLine("zu groß");
                }
                eingabe = requestNumber("geratene");
            }
            Console.WriteLine("Richtiiiiig!!!");
        }

        private int requestNumber(string input)
        {
            Console.WriteLine("gib die " + input + " Nummer an.");
            try
            {
                return Convert.ToInt32(Console.ReadLine());
            }
            catch
            {
                Console.WriteLine("Gib eine Gültige Nummer an.");
                return requestNumber(input);
            }
        }
    }
}
