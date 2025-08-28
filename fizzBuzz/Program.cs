using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace fizzBuzz {
    internal class Program {
        static void Main(string[] args)
        {
            try
            {
                Console.WriteLine("Give a number ");
                var number = GetInput();
                var FizzBuzz = new FizzBuzz();

                string result = FizzBuzz.GetResult(number);
                Console.WriteLine(result);
            } catch (Exception)
            {

                throw;
            }
        }
        private static int GetInput()
        {
            while (true)
            {
                if (int.TryParse(Console.ReadLine(), out int input))
                {
                    return input;
                }
                Console.WriteLine("You did not enter a valid number. Try again:");
            }
        }
        public class FizzBuzz {
            public string GetResult(int number)
            {
                if (number % 3 == 0 && number % 5 == 0)
                {
                    return "FizzBuzz";
                } else if (number % 3 == 0)
                {
                    return "Fizz";
                } else if (number % 5 == 0)
                {
                    return "Buzz";
                } else
                {
                    return number.ToString();
                }
            }
        }
    }
}
