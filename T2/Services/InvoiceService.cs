using System;
using System.Collections.Generic;
using System.Text;

namespace T2.Services
{
    internal class InvoiceService
    {
        public void StartInvoice()
        {
            string[] foodItems = {"Salat", "Erdnüsse"};
            string[] drinkItems = { "Kaffee", "Tee" };
            double[] foodPrices = {16, 0};
            double[] drinkPrices = {3, 4};
            int f = 0;
            int d = 0;
            double fsum = 0;
            double dsum = 0;
            double fsumvat = 0;
            double dsumvat = 0;
            Console.WriteLine("Invoice:");
            Console.WriteLine("----------------------");
            while (f < foodItems.Length)
            {
                if (foodPrices[f] == 0)
                {
                    System.Console.WriteLine(
                        foodItems[f] + ": gratis"
                    );
                    ++f;
                }
                else
                {
                    Console.WriteLine(foodItems[f] + ": " + foodPrices[f] + " EURO (exkl.MwSt.)");
                    fsum = fsum + foodPrices[f];
                    ++f;
                }
            }
            while (d < drinkItems.Length)
            {
                if (drinkPrices[d] == 0)
                {
                    Console.WriteLine(drinkItems[d] + ": gratis");
                    ++d;
                }
                else
                {
                    Console.WriteLine(drinkItems[d] + ": " + drinkPrices[d] + " EURO (exkl.MwSt.)");
                    dsum = dsum + drinkPrices[d];
                    ++d;
                }
            }
            Console.WriteLine("----------------------");
            fsumvat = fsum + ((fsum /100) * 10);
            dsumvat = dsum + ((dsum /100) * 20);
            Console.WriteLine("Total: {0:F2} EURO (inkl. MwSt.)",(fsumvat+dsumvat));
        }

    }
}
