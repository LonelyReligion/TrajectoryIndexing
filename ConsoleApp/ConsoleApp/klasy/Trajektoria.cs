using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp.klasy
{
    internal class Trajektoria
    {
        Punkt? poczatek_podrozy; //zeby bylo widac czy juz zaczelismy czy nie, gdy mamy tylko 1
        public virtual ICollection<Segment> lista_segmentów { get; set; } = new List<Segment>();
        public void dodaj_punkt(Punkt p) {
            if (lista_segmentów.Count == 0)
            {
                poczatek_podrozy = p;
            }
            else 
            {
                lista_segmentów.Add(new Segment() { poczatek = lista_segmentów.Last().koniec, koniec = p });
            }
        }
    }
}
