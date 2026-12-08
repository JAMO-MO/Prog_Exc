using System;
using System.Collections.Generic;
using System.Runtime.InteropServices.Marshalling;
using System.Text;

namespace T1.Services
{
    internal class LicenceCalculatorService
    {
        public void StartLicenceCalculator()
        {
            int userCount = 0;
            const decimal licencePrice = 4.99M;
            decimal fullPrice = 0;
            decimal discountPercent = 0;
            decimal discountSum = 0;
            decimal endPrice = 0;

            Console.WriteLine("Enter amount of Users: ");
            userCount = Convert.ToInt32(Console.ReadLine());

            fullPrice = userCount * licencePrice;

            if(userCount > 14)
            {
                discountPercent = 10;
            }
            else if (userCount > 4)
            {
                discountPercent = 5;
            }
            else
            {
                discountPercent = 0;
            }
            discountSum = (fullPrice / 100) * discountPercent;
            endPrice = fullPrice - discountSum;
            Console.WriteLine("--LicenceCalculator--");
            Console.WriteLine("User Count: " + userCount);
            Console.WriteLine("By Having " + userCount +" Users, you are granted a discount of " + discountPercent +"%");
            Console.WriteLine("Discount amount: " + discountSum.ToString("F2") + " EUR");
            Console.WriteLine("The costs of the licences will be: "+ endPrice.ToString("F2") +" EUR");
        }
    }
}
