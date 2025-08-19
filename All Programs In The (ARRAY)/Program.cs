using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace All_Programs_In_The__ARRAY_
{
    internal class Program
    {
        static void Main(string[] args)
        {

            string[] names = { "sahil", "shanib", "shyaan", "faizan", "moin", "ahmad", "mohammad", "yousuf", "qayyoom" };
            Console.WriteLine("enter a names to check:");
            string name = Console.ReadLine();
            bool flag = false;
            for (int i = 0; i < names.Length; i++)
            {
                if (names[i] == name)
                {
                    flag = true;
                }
            }
            if (flag)
            {
                Console.WriteLine($"{name} is present in the array");
            }
            else
            {
                Console.WriteLine($"{name} is not present inm the array");
            }

            Console.WriteLine("-----------------------------------------------");

            string[] words = { "sentence", "paragraph", "array", "sentence" };
            bool duplicatefound = false;


            for (int i = 0; i < words.Length; i++)
            {
                for (int j = i + 1; j < words.Length; j++)
                {
                    if (words[i] == words[j])
                    {
                        Console.WriteLine("Duplicate  found:" + words[i]);
                        duplicatefound = true;
                    }
                }
            }
            if (!duplicatefound)
            {
                Console.WriteLine("NO Duplicates found");
            }

            Console.WriteLine("-----------------------------------------------");

            int[] numbers3 = { 11, 12, 13, 14 };

            for (int a = 0; a < numbers3.Length; a++)
            {
                if (numbers3[a] % 2 == 0)
                {
                    Console.WriteLine("number[a] is is even");
                }
                else
                {
                    Console.WriteLine("numbers[a] is odd");
                }
            }

            Console.WriteLine("-----------------------------------------------");

            int[] numbers = { 11, 12, 13, 14 };
            int sum = 0;
            for (int i = 0; i < numbers.Length; i++)
            {
                sum += (numbers[i]);
            }
            Console.WriteLine(sum);

            Console.WriteLine("-----------------------------------------------");

            int[] numbers1 = { 11, 12, 13, 14 };
            int largest = numbers1[0];
            for (int i = 0; i < numbers1.Length; i++)
            {
                if (numbers1[i] > largest)
                {
                    largest = (numbers1[i]);

                }
            }
            Console.WriteLine("largest number:" + largest);

            Console.WriteLine("-----------------------------------------------");

            int[] numbers2 = { 11, 12, 45, 36, 55 };
            int First = int.MinValue;
            int Second = int.MinValue;
            for (int i = 0; i < numbers2.Length; i++)
            {
                if (numbers2[i] > First)
                {
                    Second = First;
                    First = numbers2[i];
                }
                else if (numbers2[i] > Second && numbers2[i] != First)
                {
                    Second = numbers2[i];
                }
            }
            if (Second == int.MinValue)
            {
                Console.WriteLine("there is no second largest number");
            }
            else
            {
                Console.WriteLine(" Second Largest Number is :" + Second);
            }
        }
    }
}