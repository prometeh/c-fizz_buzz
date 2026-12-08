using System;

namespace FizzBuzz
{
    class Program {
        static void Main(string[] args)
        {
            Console.WriteLine("Hello, World!");
            Console.Write("What is your name?: ");
            var yourName = Console.ReadLine();
            Console.WriteLine("Hello " + (yourName == "" ? "John Doe" : yourName) + "!");
            
            for (var i = 0; i < 3; i++)
            {
                
                Console.Write(". ");
                Task.Delay(TimeSpan.FromSeconds(1)).Wait();
            }
            Task.Delay(TimeSpan.FromSeconds(2)).Wait();
            Console.Clear();
            Console.WriteLine("Please enter a number between 1 and 50, " +
                              "I'll print each one with fizzes, buzzes and fizz buzzes");
            Console.Write("Your number is: ");
            var input = Console.ReadLine().Trim();
            try
            {
                var number = int.Parse(input);
                if (number is > 0 and < 51)
                {
                    foreach (var num in Enumerable.Range(1, number))
                    {
                        if (num % 3 == 0 && num % 5 == 0) {
                            Console.WriteLine("FizzBuzz");
                        
                        } else if (num % 3 == 0) {Console.WriteLine("Fizz");}
                        else if (num % 5 == 0) {Console.WriteLine("Buzz");}
                        else
                        {
                            Console.WriteLine(num);
                        }
                    }
                    
                }
                else
                {
                    Console.WriteLine("Number is out of range, try again!");
                }
            }
            catch (FormatException e)
            {
                Console.Error.WriteLine(e.Message);
                Console.WriteLine("Please try again and write a number in digit format!");
            }
            
        }
        
    }
}
