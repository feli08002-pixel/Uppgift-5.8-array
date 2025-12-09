using System;

namespace Uppgift_5._8_array
{
    class Program
    {
        static void Main(string[] args)
        {
            int[] tal = { 123214, 591849, 6767, 624323, 342413 };   

            for (int i = 0; i < tal.Length; i++)
            {
                string talText = tal[i].ToString();
                for (int j = 0; j < talText.Length; j++)
                {
                    Console.Write(talText[j]);
                    Thread.Sleep(100);
                }
                Console.WriteLine();
                Thread.Sleep(500);
            }
        }
    }
}








