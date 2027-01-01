using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using System.Threading;

namespace ConsoleApp.narzędzia
{
    internal class Generator
    {
        private static Generator _instancja;

        //nim zaimplementujemy drzewo str do  konca musimy sprawdzic czy to dziala
        //potrzebujemy do tego przykladowych danych
        //to tez jeszcze nie odzwierciedla tego, jak bedzie to wygladalo w ostatecznym projekcie
        //ten plik to szkielet atp

        //singleton
        private Generator() { 

        }
        private static readonly object _lock = new object(); //bezpieczenstwo watkow
        public static Generator pobierzInstancje() {
            if (_instancja == null)
            {
                lock (_lock)
                {
                    if (_instancja == null)
                    {
                        _instancja = new Generator();
                    }
                }
            }
            return _instancja;
        }

        decimal x_min = 14.07m;
        decimal y_min = 49m;
        decimal x_max = 24.09m;
        decimal y_max = 54.5m;

        private Random rnd = Random.Shared;
        public (decimal, decimal) generujPoczątekTrasy() 
        {
            //wyznaczamy losowy punkt startowy
            decimal x = x_min + (decimal)rnd.NextDouble() * (x_max - x_min);
            decimal y = y_min + (decimal)rnd.NextDouble() * (y_max - y_min);
            return (x, y);
        }

        //przekazujemy poprzednia lokalizacje
        public (decimal, decimal) generujLokalizacje(decimal x, decimal y) 
        {
            while (true) //jak co, to losujemy jeszcze raz
            {
                //losujemy kierunek
                int kierunek_x = (rnd.NextDouble() >= 0.5 ? 1 : -1);
                int kierunek_y = (rnd.NextDouble() >= 0.5 ? 1 : -1);

                //losujemy odleglosc od kunktu w jakims niewielkim zakresie
                decimal delta_x = (decimal)rnd.NextDouble() / 100.0m;
                decimal delta_y = (decimal)rnd.NextDouble() / 100.0m;

                //pilnujemy zeby nie wypasc poza zakres
                decimal nowy_x = x + kierunek_x * delta_x;
                decimal nowy_y = y + kierunek_y * delta_y;
                if (nowy_x >= x_min && nowy_x <= x_max && nowy_y >= y_min && nowy_y <= y_max) {
                    //miodzio
                    return (nowy_x, nowy_y);
                } 
            }
        }
    }
}
