using System;
using System.Collections.Generic;

namespace Github
{
    public class Recept
    {
        public string Naam { get; set; }
        public string Moeilijkheidsgraad { get; set; }
        public string Bereidingstijd { get; set; }
        public List<string> Ingrediënten { get; set; }

        public Recept(string naam, string moeilijkheidsgraad, string bereidingstijd, List<string> ingrediënten)
        {
            Naam = naam;
            Moeilijkheidsgraad = moeilijkheidsgraad;
            Bereidingstijd = bereidingstijd;
            Ingrediënten = ingrediënten;
        }

        public void ToonInfo()
        {
            Console.WriteLine($"Dit recept heet {Naam}.");
            Console.WriteLine($"De moeilijkheidsgraad is {Moeilijkheidsgraad}.");
            Console.WriteLine("Bereidingstijd: " + Bereidingstijd);
            Console.WriteLine("De ingrediënten zijn:");
            foreach (var ingrediënt in Ingrediënten)
            {
                Console.WriteLine(" - " + ingrediënt);
            }
        }
    }

    internal class Program
    {
        private static void Main(string[] args)
        {
            var recept = new Recept(
                "Pasta met tomatensaus",
                "Gemiddeld",
                "30 minuten",
                new List<string> { "Pasta", "Tomaten", "Knoflook", "Olijfolie", "Basilicum" }
            );

            recept.ToonInfo();
        }
    }
}
