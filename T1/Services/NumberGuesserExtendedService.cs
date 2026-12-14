using System;
using System.Collections.Generic;
using System.Dynamic;
using System.Linq.Expressions;
using System.Reflection.Metadata;
using System.Security.Cryptography;
using System.Text;

namespace T1.Services
{
    internal class NumberGuesserExtendedService
    {
        public void StartNumberGuesserExtended()
        {
            int min = requestNumber("min");
            int max = requestNumber("max");
            int eingabe = requestNumber("geratene");
            while (true)
            {
                int counter = 1;
                int ratezahl = Random.Shared.Next(min, max + 1);
                while (eingabe != ratezahl)
                {
                    counter++;
                    if (eingabe < ratezahl)
                    {
                        Console.WriteLine("zu klein");
                    }
                    else
                    {
                        Console.WriteLine("zu groß");
                    }
                    eingabe = requestNumber("geratene");
                }
                Console.WriteLine("Richtig!");
                Console.WriteLine("du hast " + counter + " Versuche gebraucht.");
                Console.WriteLine("Gib eine neue Zahl ein oder drück \"q\", um das Spiel zu beenden.");
                var s = Console.ReadLine();
                if (s == "q")
                {
                    break;
                }
                else if (int.TryParse(s, out eingabe))
                { }
                else
                {
                    Console.WriteLine("ungültige Eingabe!");
                    break;
                }
            }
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
