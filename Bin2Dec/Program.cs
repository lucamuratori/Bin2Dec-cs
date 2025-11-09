using System;

namespace Bin2Dec
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string binaryString;
            int counter;
            int sum;

            while (true)
            {
                Console.WriteLine("Enter a binary number: ");
                binaryString = Console.ReadLine();
                counter = 1;
                sum = 0;

                if ( binaryString.ToLower() == "exit")
                {
                    break;
                }

                foreach (char c in binaryString)
                {
                    if (c != '0' && c != '1')
                    {
                        Console.WriteLine(c + " is not a valid binary digit.");
                        break;
                    }
                    else
                    {
                        sum += (int)Char.GetNumericValue(c) * (int)Math.Pow(2, binaryString.Length - counter);
                        counter++;
                    }
                }
                if (sum != 0)
                {
                    Console.WriteLine("The decimal value of " + binaryString + " is: " + sum);
                }
            }
            
        }

    }
}
