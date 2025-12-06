
using System.IO.Pipelines;
using System.Reflection.Emit;

string DataFile = "../../../Datafiles/1_1.txt";

AdventDay day1 = new AdventDay1(Microsoft.Extensions.Logging.LogLevel.Warning);

Console.WriteLine($"Number of 0's: {day1.Problem1(DataFile)}");
Console.WriteLine($"Number of 0's: {day1.Problem2(DataFile)}");

DataFile = "../../../Datafiles/2_1.txt";
AdventDay2 day2 = new AdventDay2(DataFile, Microsoft.Extensions.Logging.LogLevel.Warning);

Console.WriteLine($"Sum of borked id's: {day2.Problem1(DataFile)}");
Console.WriteLine($"Sum of borked id's: {day2.Problem2(DataFile)}");