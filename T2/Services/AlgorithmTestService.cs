using System;
using System.Collections.Generic;
using System.Text;

namespace T2.Services
{
    internal class AlgorithmTestService
    {
        public void startAlgorithmTest()
        {
            int number1 = 2342;
            int number2 = 4223;

            int alg1 = algorithmOne(number1, number2);
            int alg2 = algorithmTwo(number1, number2);

            Console.WriteLine("Result 1: " + alg1);
            Console.WriteLine("Result 2: " + alg2);
        }

        private int algorithmOne(int number1, int number2)
        {
            int a = number1;
            if (number1 > number2)
            {
                a = number2;
            }

            while (a > 1)
            {
                if (number1 % a == 0 && number2 % a == 0)
                {
                    break;
                }
                --a;
            }

            return a;
        }

        private int algorithmTwo(int number1, int number2)
        {
            int temp;
            while (number2 != 0)
            {
                temp = number2;
                number2 = number1 % number2;
                number1 = temp;
            }
            return number1;
        }
    }
}
