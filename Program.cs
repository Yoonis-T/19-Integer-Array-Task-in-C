using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _19___Integer_Array_Task_in_C
{
    internal class Program
    {
        static void Main(string[] args)
        {

            // 1. Create and initialize an integer array with numbers from 0 to 5
            int[] numbers = { 0, 1, 2, 3, 4, 5 };

            // 4. Call the function and store the result
            int sum = SumOfNumbers(numbers);

            // 5. Print the array's length
            Console.WriteLine($"Array length: {numbers.Length}");

            // 6–7. Use if-else statements to handle checks
            if (sum > -1)
            {
                Console.WriteLine($"The total is: {sum}");
            }
            else
            {
                Console.WriteLine("Cannot add up an empty array");
            }
        }

        // 2–3. Function to return the sum of all numbers in the array
        static int SumOfNumbers(int[] array)
        {
            if (array == null || array.Length == 0)
                return -1; // indicates an empty or null array

            int sum = 0;
            foreach (int num in array)
            {
                sum += num;
            }

            return sum;
        }
    }
}
    

