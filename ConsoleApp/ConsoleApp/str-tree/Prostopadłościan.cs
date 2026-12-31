using ConsoleApp.klasy;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace ConsoleApp.STR
{
    public class Prostopadłościan
    {
        public decimal XMin;

        public decimal YMin;

        public DateTime ZMin;

        public decimal XMax;

        public decimal YMax;

        public DateTime ZMax;

        public Prostopadłościan(decimal xMin, decimal yMin, DateTime zMin, decimal xMax, decimal yMax, DateTime zMax)
        {
            if (xMin > xMax || yMin > yMax || zMin > zMax)
            {
                throw new ArgumentException("\"min\" coordinates must be less than the \"max\" ones");
            }
            XMin = xMin;
            YMin = yMin;
            XMax = xMax;
            YMax = yMax;
            ZMin = zMin;
            ZMax = zMax;
        }

        public Prostopadłościan(Segment seg)
        {
            XMin = (seg.poczatek.Dlugosc < seg.koniec.Dlugosc ? seg.poczatek.Dlugosc : seg.koniec.Dlugosc);
            YMin = (seg.poczatek.Szerokosc < seg.koniec.Szerokosc ? seg.poczatek.Szerokosc : seg.koniec.Szerokosc);
            ZMin = (seg.poczatek.t < seg.koniec.t ? seg.poczatek.t : seg.koniec.t);

            XMax = (seg.poczatek.Dlugosc > seg.koniec.Dlugosc ? seg.poczatek.Dlugosc : seg.koniec.Dlugosc);
            YMax = (seg.poczatek.Szerokosc > seg.koniec.Szerokosc ? seg.poczatek.Szerokosc : seg.koniec.Szerokosc);
            ZMax = (seg.poczatek.t > seg.koniec.t ? seg.poczatek.t : seg.koniec.t);
        }

        public static bool operator ==(Prostopadłościan a, Prostopadłościan b) {
            bool wynik = (a.XMin == b.XMin) && (a.XMax == b.XMax) && (a.YMin == b.YMin) && (a.YMax == b.YMax) && (a.ZMin == b.ZMin) && (a.ZMax == b.ZMax);
            return wynik;
        }

        public static bool operator !=(Prostopadłościan a, Prostopadłościan b)
        {
            return !(a == b);
        }

        //ignorujemy wymiar czasu
        public bool Contains(Rectangle other)
        {
            return (other.YMax >= YMin) && (other.YMin <= YMax) && (other.XMax >= XMin) && (other.XMin <= XMax);
        }
        public bool Contains(Prostopadłościan other)
        {
            return (other.YMax >= YMin) && (other.YMin <= YMax) && (other.XMax >= XMin) && (other.XMin <= XMax) && (other.ZMax >= ZMin) && (other.ZMin <= ZMax);
        }
        public bool Contains(Segment segment)
        {
            Prostopadłościan z_segmentu = new Prostopadłościan(segment);   
            return Contains(z_segmentu);
        }

        public bool Intersects(Prostopadłościan other)
        {
            return XMin < other.XMax && XMax > other.XMin && YMin < other.YMax && YMax > other.YMin && ZMin < other.ZMax && ZMax > other.ZMin;
        }

        public bool Intersects(Segment other)
        {
            return Intersects(new Prostopadłościan(other));
        }


        public bool Intersects(Rectangle other)
        {
            return XMin < other.XMax && XMax > other.XMin && YMin < other.YMax && YMax > other.YMin;
        }

        public decimal Distance(Prostopadłościan r)
        {
            decimal xDistance = Math.Max(0, Math.Max(XMin, r.XMin) - Math.Min(XMax, r.XMax));
            decimal yDistance = Math.Max(0, Math.Max(YMin, r.YMin) - Math.Min(YMax, r.YMax));
            return xDistance + yDistance;
        }

        public Prostopadłościan EnlargedBy(Segment other)
        {
            return EnlargedBy(new Prostopadłościan(other));
        }

        public Prostopadłościan EnlargedBy(Prostopadłościan other)
        {
            return new Prostopadłościan(
                Math.Min(XMin, other.XMin),
                Math.Min(YMin, other.YMin),
                (ZMin < other.ZMin ? ZMin : other.ZMin),
                Math.Max(XMax, other.XMax),
                Math.Max(YMax, other.YMax),
                (ZMax > other.ZMax ? ZMax : other.ZMax)
            );
        }

        public Prostopadłościan EnlargedBy(decimal x, decimal y, DateTime z)
        {
            return new Prostopadłościan(
                Math.Min(XMin, x),
                Math.Min(YMin, y),
                (ZMin < z ? ZMin : z),
                Math.Max(XMax, x),
                Math.Max(YMax, y),
                (ZMax > z ? ZMax : z)
            );
        }

        public void Enlarge(Prostopadłościan other)
        {
            XMin = Math.Min(XMin, other.XMin);
            YMin = Math.Min(YMin, other.YMin);
            XMax = Math.Max(XMax, other.XMax);
            YMax = Math.Max(YMax, other.YMax);
        }

        public void Enlarge(decimal x, decimal y)
        {
            XMin = Math.Min(XMin, x);
            YMin = Math.Min(YMin, y);
            XMax = Math.Max(XMax, x);
            YMax = Math.Max(YMax, y);
        }

        public decimal Area()
        {
            return (XMax - XMin) * (YMax - YMin);
        }


    }
}
