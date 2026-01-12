using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Arrays_ExamPract
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //Arrays 
            int[] marks = new int[10];
            int i;



            Console.WriteLine($"Please enter 10 marks:");
            for (i = 0; i < marks.Length; i++)
            {
                Console.WriteLine($"You've entered {i } out of 10");
                marks[i] = Convert.ToInt32(Console.ReadLine());

                if (marks[i] > 100 || i < 0)
                {
                    Console.WriteLine("Invalid mark");
                    break;
                }
            }

           

            Console.WriteLine("Here are all the student marks");
            foreach (var mark in marks)
            {
                Console.WriteLine($"Student mark: {mark}");
            }

            //Calculations
            Console.WriteLine("Average Mark:");
            Console.WriteLine(marks.Max() - marks.Min());

            Console.WriteLine("Highest Mark:");
            Console.WriteLine(marks.Max());

            Console.WriteLine("Lowest Mark:");
            Console.WriteLine(marks.Min());

            //Sorted Array
            Array.Sort(marks);
            Console.WriteLine($"Here is the sorted array from smallest to biggest:");
            foreach (var mark in marks)
            {
                Console.WriteLine($"student{i}: {mark}");
            }

            //reverse array
            Array.Reverse(marks);
            Console.WriteLine($"Here is the sorted array from smallest to biggest:");
            foreach (var mark in marks)
            {
                Console.WriteLine($"student{i}: {mark}");
            }

        }
    }
}
