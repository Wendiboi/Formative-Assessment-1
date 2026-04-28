using System;
using SectionAQuestion1.Helpers;

Console.Write("Enter Student Name: ");
var name = Console.ReadLine();

Console.Write("Enter mark for Subject 1: ");
var mark1 = Convert.ToInt32(Console.ReadLine());

Console.Write("Enter mark for Subject 2: ");
var mark2 = Convert.ToInt32(Console.ReadLine());

Console.Write("Enter mark for Subject 3: ");
var mark3 = Convert.ToInt32(Console.ReadLine());

var generalHelper = new General();
var totalMarks = generalHelper.TotalMarks(mark1, mark2, mark3);
var averageMarks = generalHelper.AverageMarks(totalMarks);
var result = generalHelper.PassOrFail(averageMarks);

Console.WriteLine("\n====== STUDENT RESULTS ======");
Console.WriteLine($"Student Name: {name}");
Console.WriteLine($"Total Marks: {totalMarks}");
Console.WriteLine($"Average Marks: {averageMarks:F2}");
Console.WriteLine($"Result: {result}");
Console.WriteLine($"Result Issued at: {DateTime.Now}");
