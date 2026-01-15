// See https://aka.ms/new-console-template for more information

using ConsoleApp1;

class Program 
 {
     private static void Main()
     {
         Console.WriteLine("Welcome, to rolling dices!");
         Console.WriteLine("How many dice roll would you like to simulate?");
         
         string answer = Console.ReadLine();
         int numrolls = int.Parse(answer);
         int[] result = DiceRoller.Simulatroll(numrolls);
         
         Console.WriteLine("\nDICE ROLLING SIMULATION RESULTS");
         Console.WriteLine("Each \"*\" represents 1% of the total number of rolls");
         Console.WriteLine($"Total number of rolls = {numrolls}. \n");

         for (int i = 0; i < result.Length; i++)
         {
             int percentage = (result[i] * 100) / numrolls;
             Console.WriteLine($"{i + 2}: {new string('*', percentage)}");
         }
         Console.WriteLine("Thank you for using the dice throwing similator. Goodbye!");
     }
     
 }

