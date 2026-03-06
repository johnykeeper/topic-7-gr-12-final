using static System.Runtime.InteropServices.JavaScript.JSType;

namespace topic_7_gr_12
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Random generator = new Random();
            List<int> numbers = new List<int>();
            

            for (int i = 0; i < 25; i++)
            {
                numbers.Add(generator.Next(0, 26));
                Console.Write(numbers[i] + ", ");
            }
            Console.WriteLine();
            Console.WriteLine("press enter to sort them");
            Console.ReadLine();
            numbers.Sort();
            for (int i = 0; i < 25; i++)
                 Console.Write(numbers[i] + ", ");




        }
    }
}
