using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Biblioteca
{
    internal class Libro
    {
        public string Autore {  get; set; }
        public string Titolo { get; set; }
        public int AnnoPubblicazione { get; set; }
        public string Editore { get; set; }
        public int NumeroPagine { get; set; }

        public Libro(string _autore, string _titolo, int _annoPubblicazione, string _editore, int _numeroPagine)
        {
            Autore = _autore;
            Titolo = _titolo;
            AnnoPubblicazione = _annoPubblicazione;
            Editore = _editore;
            NumeroPagine = _numeroPagine;
        }

        public override string ToString()
        {
            return $"Titolo: {Titolo}, Autore: {Autore}, Numero pagine: {NumeroPagine}, Editore: {Editore}, Anno di pubblicazione: {AnnoPubblicazione}";
        }

        public string ReadingTime()
        {
            if(NumeroPagine < 100)
            {
                return "Tempo di lettura pari a 1 ora"; 
            }
            else if(NumeroPagine > 100 && NumeroPagine < 200)
            {
                return "Tempo di lettura pari a 2 ore";
            }
            else
            {
                return "Tempo di lettura superiore a 2 ore";
            }
        }
    }
}
