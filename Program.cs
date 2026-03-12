using System;
using System.ComponentModel.Design;
using System.Diagnostics.CodeAnalysis;
using System.Diagnostics.Metrics;
using System.Numerics;
using System.Reflection.Emit;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace topic_7_gr_12
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string choice = "";
            while (choice != "q")
            {
                Console.WriteLine("Menu");
                Console.WriteLine("1 For numbers");
                Console.WriteLine("2 For vegetables");
                Console.WriteLine("q To end the program");
                choice = Console.ReadLine().ToLower().Trim();
                if (choice == "1")
                    numbersProgram();
                else if (choice == "2")
                    vegetables();
                else if (choice != "q")
                {
                    Console.Clear();
                    Console.WriteLine("invalid answer");
                    Console.ReadLine();
                }

                    Console.Clear();
            }

        }

        public static void numbersProgram()
        {
            Random generator = new Random();
            List<int> numbers = new List<int>();
            string choice = "";
            int numberRemove,numberAdd, numberCount;
            int numOccurence = 0;
            int sum = 0;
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
                Console.WriteLine("press 6 to print the largest number");
                Console.WriteLine("press 7 to print the smallest number");
                Console.WriteLine("press 8 to print the sum of the numbers");
                Console.WriteLine("press q to leave");
                choice = Console.ReadLine().ToLower().Trim();
                if (choice == "1")
                {
                    numbers.Sort();
                    for (int i = 0; i < numbers.Count; i++)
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
                    numOccurence = 0;
                    for (int i = 0; i < numbers.Count(); i++)
                    {
                        if (numbers[i] == numberCount)
                            numOccurence++;
                    }
                    Console.WriteLine($"the number {numberCount} appears {numOccurence} times");
                    Console.ReadLine();

                }
                if(choice == "6")
                {
                    int highestNumber = numbers.Max();
                    Console.WriteLine($"the highest number is {highestNumber}");
                    Console.ReadLine();

                }
                if (choice == "7")
                {
                    int smallestNumber = numbers.Min();
                    Console.WriteLine($"the smallest number is {smallestNumber}");
                    Console.ReadLine();

                }
                if(choice == "8")
                {
                    sum = 0;
                    for (int i = 0; i < numbers.Count(); i++)
                    {
                        sum = sum + numbers[i];
                        
                    }
                    Console.WriteLine($"the sum is {sum}");
                    Console.ReadLine();
                }




            }



        }
        public static void vegetables()
        {
            List<string> vegies = new List<string> { "CARROT", "BEET", "CELERY", "RADISH", "CABBAGE" };
            List<string> allVegies = new List<string> {"artichoke","arugula","asparagus","bamboo shoots","bean sprouts","beetroot","belgian endive","bell pepper","bitter melon",
            "bok choy","broccoli","broccoli rabe","brussels sprouts","burdock root","butternut squash","cabbage (green)","cabbage (red)",
            "cabbage (savoy)","calabash","capers","carrot","cassava","cauliflower","celeriac","celery","chayote","chickpeas (green)",
            "chinese broccoli","collard greens","corn","courgette","cucumber","daikon radish","delicata squash","dill pickle cucumber",
            "drumstick pods","eggplant","endive","escarole","fennel","fiddlehead ferns","garlic","ginger root","green beans",
            "green peas","habanero pepper","horseradish","hubbard squash","iceberg lettuce","jalapeño pepper","jerusalem artichoke",
            "jicama","kale","kohlrabi","leek","lemongrass","lentil sprouts","lettuce (romaine)","lettuce (leaf)","lotus root",
            "malabar spinach","mushroom","mushroom (portobello)","mushroom (shiitake)","mustard greens","napa cabbage",
            "new zealand spinach","okra","onion" ,"parsnip","pattypan squash","pea shoots",
            "poblano pepper","potato","pumpkin","purslane","radicchio","radish","rhubarb","rutabaga","scallion (green onion)",
            "seaweed","shallot","snap peas","snow peas","sorrel","spaghetti squash","spinach","sweet corn","sweet pepper",
            "sweet potato","swiss chard","taro root","tomatillo","tomato","turnip","water chestnut","watercress","wax beans",
            "yam","yellow squash","zucchini"};
            string choice = "";
            int numbervegetable;
            string vegetableRemove, vegetableSearch, vegetableAdd;
            while (choice != "q")
            {
                Console.Clear();
                for (int i = 0; i < vegies.Count(); i++)
                    Console.Write(vegies[i] + ", ");
                Console.WriteLine();
                Console.WriteLine("press 1 to remove a vegetable by number");
                Console.WriteLine("press 2 to remove a vegetable by value");
                Console.WriteLine("press 3 to search for a vegetable");
                Console.WriteLine("press 4 to add a vegetable");
                Console.WriteLine("press 5 to sort the list");
                Console.WriteLine("press 6 to clear the list");
                Console.WriteLine("press q to go back");
                choice = Console.ReadLine().ToLower().Trim();
                if (choice == "1")
                {
                    Console.WriteLine("what vegetable would you like to remove? by number 1, 2, 3, etc");
                    while (!int.TryParse(Console.ReadLine(), out numbervegetable))
                        Console.WriteLine("Invalid input");
                    if (numbervegetable > vegies.Count)
                    {
                        Console.WriteLine("that is not a option");
                        Console.ReadLine();
                    }
                    if(numbervegetable < vegies.Count)
                        vegies.RemoveAt(numbervegetable - 1);
                   

                }
                else if(choice == "2")
                {
                    Console.WriteLine("what vegetable would you like to remove");
                    vegetableRemove = Console.ReadLine().ToUpper().Trim();
                    for (int i = 0; i < vegies.Count(); i++)
                    {
                        if(vegetableRemove.Contains(vegies[i]))
                        {
                            vegies.Remove(vegies[i]);
                        }
                    }

                }
                else if (choice == "3")
                {
                    Console.WriteLine("what vegetable do you want to search for?");
                    vegetableSearch = Console.ReadLine().ToUpper().Trim();
                    for (int i = 0; i < vegies.Count(); i++)
                    {
                        if (vegetableSearch.Contains(vegies[i]))
                        {
                            Console.WriteLine($"{vegetableSearch} is in position {i + 1}");
                            Console.ReadLine();
                        }

                    }
                }
                else if (choice == "4")
                {
                    Console.WriteLine("what vegetable would you like to add?");
                    vegetableAdd = Console.ReadLine().ToUpper().Trim();


                    for (int i = 0; i < vegies.Count(); i++)
                    {
                        if (vegetableAdd.Contains(vegies[i]))
                        {
                            Console.WriteLine($"that vegetable is already in the list");
                            Console.ReadLine();
                            vegetables();
                        }
                    }
                    vegetableAdd = vegetableAdd.ToLower();
                    bool valid = false;
                    for (int i = 0; i < allVegies.Count(); i++)
                    {

                        if (vegetableAdd.Contains(allVegies[i]))
                        {
                            vegetableAdd = vegetableAdd.ToUpper();
                            vegies.Add(vegetableAdd);
                            valid = true;
                        }

                    }
                    if (!valid)
                    {
                        Console.WriteLine("thats is not a vegetabble");
                        Console.ReadLine();
                    }
                    
                }
                else if(choice == "5")
                {
                    vegies.Sort();

                }
                else if (choice == "6")
                {
                    vegies.Clear();

                }
                else
                {
                    Console.WriteLine("invalid input");
                    Thread.Sleep(700);
                }

            }
        }

    }
}
