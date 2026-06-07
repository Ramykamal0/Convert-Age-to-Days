//Create a function that takes the age in years and returns the age in days.


using System;
namespace ConvertAgetoDays

{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Enter your age in years: ");
            int age = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine($"{AgeToDays(age)}");
        }
        static int AgeToDays(int age)
        {
            return age * 365;
        }
    }
}
 