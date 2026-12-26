using ConsoleApp.baza;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp.klasy
{
    internal abstract class Pojazd
    {
        Trajektoria trajektoria = new Trajektoria();
        public bool w_podrozy { get; private set; }

        public Pojazd() {
            w_podrozy = false;
        }
        void zarejestruj_przejazd() {
            w_podrozy = true; //tu powinno zaczac sie odpytywanie pojazdu o pozycje co jakis czas
        }
        void zarejestruj_przystanek(decimal x, decimal y) { 
            DateTime teraz = DateTime.Now;
            trajektoria.dodaj_punkt(new Punkt() { Dlugosc = x, Szerokosc = y }, teraz);
        }
        void zarejestruj_koniec() {
            w_podrozy = false;
        }
    }
}
