using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp.narzędzia
{
    internal class Generator
    {
        //nim zaimplementujemy drzewo str do  konca musimy sprawdzic czy to dziala
        //potrzebujemy do tego przykladowych danych
        //to tez jeszcze nie odzwierciedla tego, jak bedzie to wygladalo w ostatecznym projekcie
        //ten plik to szkielet atp
        public Generator() { }

        decimal x_min = 14.07m;
        decimal y_min = 49m;
        decimal x_max = 24.09m;
        decimal y_max = 54.5m;

        public (decimal, decimal) generujPoczątekTrasy() 
        {
            //wyznaczamy losowy punkt startowy
            throw new NotImplementedException();
        }

        public (decimal, decimal) generujLokalizacje() 
        {
            //losujemy odleglosc od kunktu w jakims niewielkim zakresie
            //losujemy kierunek
            //pilnujemy zeby nie wypasc poza zakres
            //jak co to losujemy jeszcze raz
            throw new NotImplementedException();
        }
    }
}
