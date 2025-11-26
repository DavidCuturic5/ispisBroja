using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ispisBroja
{
    internal class Program
    {
        static void Main(string[] args)
        {

            Console.WriteLine("Unesite brojeve:");
            string unos = Console.ReadLine();
            int[] brojevi = unos.Split(' ').Select(int.Parse).ToArray();

            int najmanji = brojevi.Min();
            int najveći = brojevi.Max();

            Console.WriteLine($"Najmanji broj: {najmanji}");
            Console.WriteLine($"Najveći broj: {najveći}");

            Console.ReadKey();


        }
    }
}
