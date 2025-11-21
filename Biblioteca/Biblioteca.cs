using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Biblioteca
{
    internal class Biblioteca
    {
        public string Nome {  get; set; } //nome della biblioteca
        public string Via { get; set; }
        public int OrarioApertura { get; set; }
        public int OrarioChiusura { get; set; }
        List<Libro> libri = new List<Libro>();

        public Biblioteca(string _nome, string _via, int _orarioApertura, int _orarioChiusura) //creazione costruttore con parametri
        {
            Nome = _nome;
            Via = _via;
            OrarioApertura = _orarioApertura;
            OrarioChiusura = _orarioChiusura;
        }
    }
}
