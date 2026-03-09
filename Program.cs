using System;
using System.Diagnostics.Metrics;
using System.Reflection.Emit;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace topic_7_gr_12
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string choice = "";
            Console.WriteLine("Menu");
            Console.WriteLine("1 For numbers");
            Console.WriteLine("q To end the program");
            choice = Console.ReadLine().ToLower().Trim();
            if (choice == "1")
                numbersProgram();
            Console.Clear();

        }

        public static void numbersProgram()
        {
            Random generator = new Random();
            List<int> numbers = new List<int>();
            string choice = "";
            int numberRemove,numberAdd, numberCount;
            int numOccurence = 0;
            for (int i = 0; i < 25; i++)
            {
                numbers.Add(generator.Next(0, 26));
            }
            Console.Clear();
            while (choice != "q")
            {
                Console.Clear();
                for (int i = 0; i < numbers.Count; i++)
                    Console.Write(numbers[i] + ", ");
                Console.WriteLine();
                Console.WriteLine("press 1 to sort the numbers");
                Console.WriteLine("press 2 to make a new list of random numbers");
                Console.WriteLine("press 3 to remove a number by value");
                Console.WriteLine("press 4 to add a number to the list");
                Console.WriteLine("press 5 to count a certain number in the list");
                Console.WriteLine("press q to leave");
                choice = Console.ReadLine().ToLower().Trim();
                if (choice == "1")
                {
                    numbers.Sort();
                    for (int i = 0; i < 25; i++)
                        Console.Write(numbers[i] + ", ");
                }
                if (choice == "2")
                {
                    numbers.Clear();
                    for (int i = 0; i < 25; i++)
                    {


                        numbers.Add(generator.Next(0, 26));
                        Console.Write(numbers[i] + ", ");
                    }

                }
                if (choice == "3")
                {
                    Console.WriteLine("what number would you like to remove?");
                    while (!int.TryParse(Console.ReadLine(), out numberRemove))
                        Console.WriteLine("Invalid input");
                    numbers.RemoveAll(item => item == numberRemove);
                    for (int i = 0; i < numbers.Count(); i++)
                        Console.Write(numbers[i] + ", ");

                }
                if (choice == "4")
                {
                    Console.WriteLine("what number would you like to add?");
                    while (!int.TryParse(Console.ReadLine(), out numberAdd))
                        Console.WriteLine("Invalid input");
                    numbers.Add((int)numberAdd);
                    for (int i = 0; i < numbers.Count(); i++)
                        Console.Write(numbers[i] + ", ");

                }
                if (choice == "5")
                {
                    Console.WriteLine("what number would you like to count?");
                    while (!int.TryParse(Console.ReadLine(), out numberCount))
                        Console.WriteLine("Invalid input");
                    for (int i = 0; i < numbers.Count(); i++)
                    {
                        if (numbers[i] == numberCount)
                            numOccurence++;
                    }
                    Console.WriteLine($"the number {numberCount} apears {numOccurence} times");
                    Console.ReadLine();

                }





            }


        }
    }
}
