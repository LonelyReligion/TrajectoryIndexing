using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp.baza
{
    internal class Trajektoria
    {
        List<(Punkt, DateTime)> lista_punktow = new List<(Punkt, DateTime)>();
        
        public void dodaj_punkt(Punkt p, DateTime dt) {
            lista_punktow.Add((p, dt));
        }
    }
}
