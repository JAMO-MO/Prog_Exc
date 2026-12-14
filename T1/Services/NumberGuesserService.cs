using System;

namespace T1.Services
{
    internal class NumberGuesserService
    {
        public void StartNumberGuesser()
        {
            int min = requestNumber("min");
            int max = requestNumber("max");

            int ratezahl = Random.Shared.Next(min, max + 1);
            int eingabe = requestNumber("geratene");

            while (eingabe != ratezahl)
            {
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
                Console.WriteLine("Gib eine gültige Nummer an.");
                return requestNumber(input);
            }
        }
    }
}