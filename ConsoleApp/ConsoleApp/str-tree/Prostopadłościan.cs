using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace RMVB_konsola.Indeks.R
{
    public class Prostopadłościan
    {
        public decimal XMin;

        public decimal YMin;

        public DateTime ZMin;

        public decimal XMax;

        public decimal YMax;

        public DateTime ZMax;

        public Prostopadłościan(DateTime zMin, decimal yMin, decimal xMin, DateTime zMax, decimal yMax, decimal xMax)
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

        public static bool operator ==(Prostopadłościan a, Prostopadłościan b) {
            bool wynik = (a.XMin == b.XMin) && (a.XMax == b.XMax) && (a.YMin == b.YMin) && (a.YMax == b.YMax) && (a.ZMin == b.ZMin) && (a.ZMax == b.ZMax);
            return wynik;
        }

        public static bool operator !=(Prostopadłościan a, Prostopadłościan b)
        {
            return !(a == b);
        }

        public bool Contains(Prostopadłościan other)
        {
            //(rect.YMax >= ch.mbr.YMin) && (rect.YMin <= ch.mbr.YMax) && (rect.XMax >= ch.mbr.XMin) && (rect.XMin <= ch.mbr.XMax)
            return (other.YMax >= YMin) && (other.YMin <= YMax) && (other.XMax >= XMin) && (other.XMin <= XMax);
            //return XMin <= other.XMin && YMin <= other.YMin && XMax >= other.XMax && YMax >= other.YMax;
        }

        public bool Contains(decimal x, decimal y)
        {
            return XMin <= x && YMin <= y && XMax >= x && YMax >= y;
        }

        public bool Intersects(Prostopadłościan other)
        {
            return XMin < other.XMax && XMax > other.XMin && YMin < other.YMax && YMax > other.YMin;
        }


        public decimal Distance(Prostopadłościan r)
        {
            decimal xDistance = Math.Max(0, Math.Max(XMin, r.XMin) - Math.Min(XMax, r.XMax));
            decimal yDistance = Math.Max(0, Math.Max(YMin, r.YMin) - Math.Min(YMax, r.YMax));
            return xDistance + yDistance;
        }

        public Prostopadłościan EnlargedBy(Prostopadłościan other)
        {
            return new Prostopadłościan(
                (ZMin < other.ZMin ? ZMin : other.ZMin),
                Math.Min(YMin, other.YMin),
                Math.Min(XMin, other.XMin),
                (ZMax > other.ZMax ? ZMax : other.ZMax),
                Math.Max(YMax, other.YMax),
                Math.Max(XMax, other.XMax)
            );
        }

        public Prostopadłościan EnlargedBy(decimal x, decimal y, DateTime z)
        {
            return new Prostopadłościan(
                (ZMin < z ? ZMin : z),
                Math.Min(YMin, y),
                 Math.Min(XMin, x),
                (ZMax > z ? ZMax : z),
                Math.Max(YMax, y),
                Math.Max(XMax, x)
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
