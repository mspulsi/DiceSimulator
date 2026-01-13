// See https://aka.ms/new-console-template for more information
using DiceSim;

RollResults results = new RollResults();

Console.WriteLine("Welcome to the dice throwing simulator!");
Console.WriteLine("How many times would you like to roll?");
int rollCount = int.Parse(Console.ReadLine());
Console.WriteLine();

Console.WriteLine("DICE ROLLING SIMULATION RESULTS");
Console.WriteLine("(Each * represents 1% of the total number of rolls.)");
Console.WriteLine("Total number of rolls = " + rollCount);
results.print(rollCount);