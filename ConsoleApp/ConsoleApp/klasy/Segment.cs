using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp.klasy
{
    public class Segment
    {
        public Punkt poczatek { get; set; }
        public Punkt koniec { get; set; }

        public virtual Trajektoria Trajektoria { get; set; }

        public decimal x_min() {
            return poczatek.Dlugosc < koniec.Dlugosc ? poczatek.Dlugosc : koniec.Dlugosc;
        }

        public decimal y_min()
        {
            return poczatek.Szerokosc < koniec.Szerokosc ? poczatek.Szerokosc : koniec.Szerokosc;
        }

        public DateTime t_min()
        {
            return poczatek.t < koniec.t ? poczatek.t : koniec.t;
        }

        public decimal x_max()
        {
            return poczatek.Dlugosc > koniec.Dlugosc ? poczatek.Dlugosc : koniec.Dlugosc;
        }

        public decimal y_max()
        {
            return poczatek.Szerokosc > koniec.Szerokosc ? poczatek.Szerokosc : koniec.Szerokosc;
        }

        public DateTime t_max()
        {
            return poczatek.t > koniec.t ? poczatek.t : koniec.t;
        }
    }
}
