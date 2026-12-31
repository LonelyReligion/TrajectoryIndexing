using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ConsoleApp.klasy;

namespace ConsoleApp.STR
{
    internal class RTreeAdapter
    {
        RTree drzewo;
        internal RTreeAdapter(RTree drzewo)
        {
            this.drzewo = drzewo;
        }

        //wypisz
        //dodaj
        internal void dodajSegment(Segment seg)
        {
            drzewo.Insert(seg);
        }

        //szukaj
        //zwraca listę urządzeń znajdujących się w zadanym prostokącie
        internal List<Segment> szukaj(Prostopadłościan box)
        {
            return drzewo.SearchBy(box);
        }

        internal List<Segment> szukaj(Rectangle rect)
        {
            return drzewo.SearchBy(rect);
        }

        internal List<Trajektoria> szukajPrzecinajacych(Rectangle rect)
        {
            return drzewo.SearchForIntersectingTrajectories(rect);
        }

        internal List<Trajektoria> szukajPrzecinajacych(Prostopadłościan box)
        {
            return drzewo.SearchForIntersectingTrajectories(box);
        }
    }
}
