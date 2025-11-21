using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
//commento di prova
namespace Biblioteca
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<Libro> listaLibri = new List<Libro>();

            Console.WriteLine("Benvenuto nella tua biblioteca");
            Console.WriteLine("Inserisci il titolo del libro che vuoi aggiungere");
            string titolo = Console.ReadLine();
            Console.WriteLine("Inserisci l'autore del libro");
            string autore = Console.ReadLine();
            Console.WriteLine("Inserisci l'anno di pubblicazione");
            int annoPubblicazione = int.Parse(Console.ReadLine());
            Console.WriteLine("Inserisci l'editore");
            string editore = Console.ReadLine();
            Console.WriteLine("Inserisci il numero delle pagine");
            int numeroPagine = int.Parse(Console.ReadLine());

            Libro libro = new Libro(autore, titolo, annoPubblicazione, editore, numeroPagine);

            libro.ToString();

            libro.ReadingTime();


            Console.WriteLine("Inserisci il nome della biblioteca da cui vuoi prendere il libro");
            string nome = Console.ReadLine();
            Console.WriteLine("Inserisci la via della biblioteca");
            string via = Console.ReadLine();
            Console.WriteLine("Inserisci l'orario di apertura");
            int orarioApertura = int.Parse(Console.ReadLine());
            Console.WriteLine("Inserisci l'orario di chiusura");
            int orarioChiusura = int.Parse(Console.ReadLine());

            Biblioteca biblioteca = new Biblioteca(nome, via, orarioApertura, orarioChiusura);
            listaLibri.Add(libro); // aggiungo il libro alla lista di libri

        }
    }
}
