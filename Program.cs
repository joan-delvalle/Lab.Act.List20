using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab.Act.List20
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<int> grades = new List<int>();
                int countA = 0, countB = 0, countC = 0, countD = 0, countF = 0;

                Console.WriteLine("Enter 10 student numerical grades (0–100):");

                for (int i = 0; i < 10; i++)
                {
                    int grade;
                    Console.Write($"Grade {i + 1}: ");
                    while (!int.TryParse(Console.ReadLine(), out grade) || grade < 0 || grade > 100)
                    {
                        Console.Write("Invalid input. Enter a number between 0 and 100: ");
                    }

                    grades.Add(grade);

                    int range = grade / 10;
                    switch (range)
                    {
                        case 10:
                        case 9:
                            countA++;
                            break;
                        case 8:
                            countB++;
                            break;
                        case 7:
                            countC++;
                            break;
                        case 6:
                            countD++;
                            break;
                        default:
                            countF++;
                            break;
                    }
                }

                Console.WriteLine("\nLetter Grade Summary ");
                Console.WriteLine($"A (90–100): {countA}");
                Console.WriteLine($"B (80–89):  {countB}");
                Console.WriteLine($"C (70–79):  {countC}");
                Console.WriteLine($"D (60–69):  {countD}");
                Console.WriteLine($"F (<60):    {countF}");

                Console.WriteLine("\nAll Numerical Grades:");
                foreach (int g in grades)
                {
                    Console.WriteLine(g);
                }
            
        }

    }

}

