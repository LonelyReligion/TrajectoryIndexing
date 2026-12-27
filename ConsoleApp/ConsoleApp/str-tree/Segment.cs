using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RMVB_konsola.Indeks.R
{
    public class Segment
    {
        public decimal XMin;

        public decimal YMin;

        public decimal ZMin;

        public decimal XMax;

        public decimal YMax;

        public decimal ZMax;

        public Segment(decimal yMin, decimal xMin, decimal yMax, decimal xMax, decimal zMin, decimal zMax)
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

        public static bool operator ==(Segment a, Segment b) {
            bool wynik = (a.XMin == b.XMin) && (a.XMax == b.XMax) && (a.YMin == b.YMin) && (a.YMax == b.YMax) && (a.ZMin == b.ZMin) && (a.ZMax == b.ZMax);
            return wynik;
        }

        public static bool operator !=(Segment a, Segment b)
        {
            return !(a == b);
        }

        public bool Contains(Segment other)
        {
            //(rect.YMax >= ch.mbr.YMin) && (rect.YMin <= ch.mbr.YMax) && (rect.XMax >= ch.mbr.XMin) && (rect.XMin <= ch.mbr.XMax)
            return (other.YMax >= YMin) && (other.YMin <= YMax) && (other.XMax >= XMin) && (other.XMin <= XMax);
            //return XMin <= other.XMin && YMin <= other.YMin && XMax >= other.XMax && YMax >= other.YMax;
        }

        public bool Contains(decimal x, decimal y)
        {
            return XMin <= x && YMin <= y && XMax >= x && YMax >= y;
        }

        public bool Intersects(Segment other)
        {
            return XMin < other.XMax && XMax > other.XMin && YMin < other.YMax && YMax > other.YMin;
        }


        public decimal Distance(Segment r)
        {
            decimal xDistance = Math.Max(0, Math.Max(XMin, r.XMin) - Math.Min(XMax, r.XMax));
            decimal yDistance = Math.Max(0, Math.Max(YMin, r.YMin) - Math.Min(YMax, r.YMax));
            return xDistance + yDistance;
        }

        public Segment EnlargedBy(Segment other)
        {
            return new Segment(
                Math.Min(XMin, other.XMin),
                Math.Min(YMin, other.YMin),
                Math.Max(XMax, other.XMax),
                Math.Max(YMax, other.YMax)
            );
        }

        public Segment EnlargedBy(decimal x, decimal y)
        {
            return new Segment(
                Math.Min(XMin, x),
                Math.Min(YMin, y),
                Math.Max(XMax, x),
                Math.Max(YMax, y)
            );
        }

        public void Enlarge(Segment other)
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
