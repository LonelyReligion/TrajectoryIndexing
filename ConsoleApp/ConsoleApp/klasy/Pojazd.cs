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
            trajektoria.dodaj_punkt(new Punkt() { Dlugosc = x, Szerokosc = y, t = teraz});
        }
        void zarejestruj_koniec() {
            w_podrozy = false;
        }

        public void przypiszTrase(List<(decimal, decimal)> lista_pkt)
        {
            //tworzymy pojazd
            //przypisujemy mu trase?
            throw new NotImplementedException();
        }

        public void rozpocznijPrzejazd()
        {
            //tu uruchamiamy wstek ktory co iles bedzie informowal o tym gdzie pojazd sie znajduje 
            //to generator generuje kolejny punkt trasy
            //(tych z listy)
            //idziemy dalej
            //powtarzamy co krok
            throw new NotImplementedException();
        }

        public void zakonczPrzejazd()
        {
            //zatrzymuje ww watek za pomoca cancellation token
            throw new NotImplementedException();
        }
    }
}
