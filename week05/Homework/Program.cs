using System;
using System.Formats.Asn1;

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Hello World! This is the Homework Project.");

        Assignments a1 = new Assignments("Gabriel", "OOP");
        Console.WriteLine(a1.GetSummary());

        MathAssignment m1 = new MathAssignment ("Roberto", "OOP", "7.3", "8-19");
        Console.WriteLine(m1.GetSummary());

        Console.WriteLine(m1.GetHomeWork());

        WritingAssignments w3 = new WritingAssignments("Mary Waters", "European History", "The Causes of World War II");
        Console.WriteLine(w3.GetSummary());
        Console.WriteLine(w3.GetWritingInformation());
    }

   

    
}