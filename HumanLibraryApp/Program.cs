// See https://aka.ms/new-console-template for more information
using HumanLibrary;

class Program
{
    static void Main()
    {
        Student s = new Student(
            19, "Femaile", 1.7, 60,
            "Ukrainian", "Christianity",
            "Student", "AA123456",
            "RB21", "CH-21");

        Console.WriteLine(s.GetInfo());
        Console.WriteLine($"BMI: {s.CalculateBMI():F2}");
    }
}