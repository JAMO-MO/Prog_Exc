using System;
using System.Collections.Generic;
using System.Numerics;
using System.Text;

namespace T2.Services
{
    internal class ParkingService
    {

        //------------ User-Input -------------
        private int ParkingspotAmount()
        {
            while (true)
            {
                Console.WriteLine("Please enter the amount of parkingspots: ");
                try
                {
                    int amount = Convert.ToInt32(Console.ReadLine());
                    if (amount > 0)
                    {
                        return amount;
                    }
                    Console.WriteLine("The amount must be greater than 0.");
                }
                catch (Exception ex)
                {
                    Console.WriteLine(ex.Message);
                }
            }
        }

        private string ReadPlate()
        {
            while (true)
            {
                Console.WriteLine("Enter numberplate: ");
                string plate = (Console.ReadLine() ?? "").Trim().ToUpper();

                if (plate != "")
                {
                    return plate;
                }
                Console.WriteLine("The numberplate must not be empty.");
            }
        }

        //------------ Logic-Methods -------------

        private void Parking(string[] spots)
        {
            string plate = ReadPlate();

            if (FindCar(spots, plate) != -1)
            {
                Console.WriteLine("There is already a car with the same numberplate.");
                return;
            }

            for (int i = 0; i < spots.Length; i++)
            {
                if (spots[i] == null)
                {
                    spots[i] = plate;
                    Console.WriteLine("Car with the plate " + plate + " is parked.");
                    return;
                }
            }

            Console.WriteLine("No parking spot available.");
        }

        private void Driveaway(string[] spots)
        {
            string plate = ReadPlate();
            int index = FindCar(spots, plate);

            if (index != -1)
            {
                spots[index] = null;
                Console.WriteLine("Car with the numberplate " + plate + " drove away.");
            }
            else
            {
                Console.WriteLine("There is no car with the numberplate " + plate);
            }
        }

        // Returns the index of the spot with this plate, or -1 if it is not parked
        private int FindCar(string?[] spots, string plate)
        {
            for (int i = 0; i < spots.Length; i++)
            {
                if (spots[i] == plate)
                {
                    return i;
                }
            }
            return -1;
        }

        public void StartParkingService()
        {
            try
            {
                int amountParkspots = ParkingspotAmount();
                string?[] spots = new string?[amountParkspots];
                bool running = true;

                while (running) 
                { 
                    Console.WriteLine("--- Select the action ---");
                    Console.WriteLine("a = Parking");
                    Console.WriteLine("b = Driveaway");
                    Console.WriteLine("q = Exit");
                    string act = (Console.ReadLine() ?? "").Trim().ToLower();

                    switch(act)
                    {
                        case "a":
                        case "parking":
                            Parking(spots);
                            break;
                        case "b":
                        case "driveaway":
                            Driveaway(spots);
                            break;
                        case "q":
                        case "exit":
                            running = false;
                            break;
                        default:
                            Console.WriteLine("Invalid Action.");
                            break;
                    }
                }

            }
            catch (Exception ex) 
            {
                Console.WriteLine(ex.Message);
            }
        }
    }
}
