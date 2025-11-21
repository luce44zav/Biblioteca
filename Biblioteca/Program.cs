using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Biblioteca
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Benvenuto nella tua biblioteca");
            Console.WriteLine("Inserisci il titolo del libro che vuoi aggiungere");
            string titolo = Console.ReadLine();
            Console.WriteLine("Inserisci l'autore del libro");
            string autore = Console.ReadLine();
            Console.WriteLine("Inserisci l'anno di pubblicazione");
            string annoPubblicazione = Console.ReadLine();
            Console.WriteLine("Inserisci l'editore");
            string editore = Console.ReadLine();
            Console.WriteLine("Inserisci il numero delle pagine");
            string numeroPagine = Console.ReadLine();

            Libro libro = new Libro(autore, titolo, annoPubblicazione, editore, numeroPagine);

            libro.ToString();
            libro.ReadingTime();


            
        }
    }
}
