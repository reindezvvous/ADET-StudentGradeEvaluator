using System;
using System.Text.RegularExpressions;

namespace StudentGradeEvaluator
{
    internal class StudentGradeEvaluator
    {
        static void Main(string[] args)
        {
            while (true)
            {
                Console.WriteLine("\n==========================================================================");
                Console.WriteLine("                     STUDENT GRADE EVALUATION SYSTEM                    ");
                Console.WriteLine("==========================================================================");

                string name;
                while (true)
                {
                    Console.Write("\nEnter Student's Full Name: ");
                    name = (Console.ReadLine() ?? "").Trim();
                    if (!string.IsNullOrWhiteSpace(name) && Regex.IsMatch(name, @"^[A-Za-z\s]+$")) break;
                    Console.WriteLine("Invalid input. Student name cannot be empty, cannot have numbers, and cannot include symbols.");
                }
                double quiz = ReadGrade("Enter Quiz Grade (0-100): ");
                double midtermExam = ReadGrade("Enter Midterm Examination Grade (0-100): ");
                double finalExam = ReadGrade("Enter Final Examination Grade (0-100): ");

                double finalGrade = (quiz * 0.30) + (midtermExam * 0.30) + (finalExam * 0.40);

                string standing = finalGrade >= 90 ? "Excellent"
                    : finalGrade >= 85 ? "Very Good"
                    : finalGrade >= 80 ? "Good"
                    : finalGrade >= 75 ? "Satisfactory"
                    : "Failed";

                string status = finalGrade >= 75 ? "PASSED" : "FAILED";

                Console.WriteLine();
                Console.WriteLine("--------------------------------------------------------------------------");
                Console.WriteLine($"Student: {name}");
                Console.WriteLine($"Final Grade: {finalGrade:F2}");
                Console.WriteLine($"Academic Standing: {standing}");
                Console.WriteLine($"Status: {status}");

                Console.WriteLine("--------------------------------------------------------------------------");
                Console.Write("\nEvaluate another student? (y/n): ");
                if ((Console.ReadLine() ?? "").Trim().ToLower() != "y") break;
            }
        }
        static double ReadGrade(string message)
        {
            while (true)
            {
                Console.Write(message);
                string read = (Console.ReadLine() ?? "").Trim();

                if (string.IsNullOrEmpty(read))
                    Console.WriteLine("Invalid grade input. Grade cannot be empty.");
                else if (!double.TryParse(read, out double g) || double.IsNaN(g) || double.IsInfinity(g))
                    Console.WriteLine("Invalid grade input. Please enter a valid number.");
                else if (g < 0 || g > 100)
                    Console.WriteLine("Invalid grade input. Grade must be between 0 and 100 only.");
                else
                    return g;
            }
        }
    }
}
