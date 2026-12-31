using ConsoleApp.klasy;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.ConstrainedExecution;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp.STR
{
    internal class RLeaf : RNode
    {

        private List<Segment> segmenty = new List<Segment>();

        public override int zwrocLiczbeDzieci()
        {
            return 0;
        }
        public RLeaf(decimal xmin, decimal ymin, DateTime dtmin, decimal xmax, decimal ymax, DateTime dtmax) : base(xmin, ymin, dtmin, xmax, ymax, dtmax)
        {
        }

        public RLeaf(Prostopadłościan r) : base(r)
        {

        }

        public override int EntriesCount()
        {
            return segmenty.Count;
        }

        public override RNode Clone()
        {
            //po wywołaniu tej fcji jest zaraz wywoływana UpdateMBR, która ustala wartości x y t
            //podane tutaj wartości nie mają znaczenia
            return new RLeaf(0, 0, DateTime.MinValue, 0, 0, DateTime.MaxValue);
        }

        public void Add(Segment seg)
        {
            segmenty.Add(seg);
        }


        public override RNode MoveEntry(RNode destination, int index)
        {
            RLeaf dest = (RLeaf)destination;
            dest.segmenty.Add(segmenty[index]);
            return this;
        }

        public override RNode RemoveEntry(int index)
        {
            segmenty.RemoveAt(index);
            return this;
        }

        public override decimal Distance(int i, int j)
        {
            //metryka taksówkarska
            //obliczamy srodki bryl
            //bryla i
            decimal x_1 = (segmenty[i].poczatek.Dlugosc + segmenty[i].koniec.Dlugosc) / 2;
            decimal y_1 = (segmenty[i].poczatek.Szerokosc + segmenty[i].koniec.Szerokosc) / 2;
            
            //w dniach, sekundach? miesiacach? czy jezeli sa w innym czasie to jest sens je łączyć?
            //no nie, ale teraz robimy wersje do poprawy zgodnie z dokumentem
            //minuta dla np autobusow wydaje mi sie rozsadna, ale x i y sa w stopniach to podziele na 100 zeby impakt nie byl za duzy moze 
            decimal t_1 = ((segmenty[i].poczatek.t.Minute + segmenty[i].koniec.t.Minute) / 2)/100;

            //bryla j
            decimal x_2 = (segmenty[j].poczatek.Dlugosc + segmenty[j].koniec.Dlugosc) / 2;
            decimal y_2 = (segmenty[j].poczatek.Szerokosc + segmenty[j].koniec.Szerokosc) / 2;

            //w dniach, sekundach? miesiacach? czy jezeli sa w innym czasie to jest sens je łączyć?
            //no nie, ale teraz robimy wersje do poprawy zgodnie z dokumentem
            //minuta dla np autobusow wydaje mi sie rozsadna, ale x i y sa w stopniach to podziele na 100 zeby impakt nie byl za duzy moze 
            decimal t_2 = ((segmenty[j].poczatek.t.Minute + segmenty[j].koniec.t.Minute) / 2) / 100;

            decimal xDistance = Math.Max(x_1, x_2);
            decimal yDistance = Math.Max(y_1, y_2);
            decimal tDistance = Math.Max(t_1, t_2);
            return xDistance + yDistance + tDistance;
        }

        public override void Insert(Segment dev, TreeWalker adaptor)
        {
            segmenty.Add(dev);
            if (segmenty.Count > MAX_ITEM_COUNT)
            {
                adaptor.Split(this);

            }
        }

        public override void UpdateMBR()
        {
            mbb.XMin = decimal.MaxValue;
            mbb.YMin = decimal.MaxValue;
            mbb.ZMin = DateTime.MaxValue;

            mbb.XMax = decimal.MinValue;
            mbb.YMax = decimal.MinValue;
            mbb.ZMax = DateTime.MinValue;

            foreach (Segment seg in segmenty)
            {
                mbb.XMin = Math.Min(mbb.XMin, seg.x_min());
                mbb.YMin = Math.Min(mbb.YMin, seg.y_min());
                mbb.ZMin = (mbb.ZMin < seg.t_min() ? mbb.ZMin : seg.t_min());
                
                mbb.XMax = Math.Max(mbb.XMax, seg.x_max());
                mbb.YMax = Math.Max(mbb.YMax, seg.y_max());
                mbb.ZMax = (mbb.ZMax > seg.t_max() ? mbb.ZMax : seg.t_max());
            }

        }

        public override void SplitEntries(RNode pNode, RNode kNode)
        {
            decimal maxDiff = decimal.MinValue;
            Segment segmentsToAdd = null;
            RLeaf destination = (RLeaf)pNode;

            foreach (Segment seg in segmenty)
            {
                decimal distP = pNode.mbb.EnlargedBy(seg).Area() - pNode.mbb.Area();
                decimal distK = kNode.mbb.EnlargedBy(seg).Area() - kNode.mbb.Area();
                decimal diff = Math.Abs(distP - distK);

                if (diff > maxDiff)
                {
                    maxDiff = diff;
                    segmentsToAdd = seg;
                    if (distP > distK)
                    {
                        destination = (RLeaf)kNode;
                    }
                    else
                    {
                        destination = (RLeaf)pNode;
                    }
                }
            }
            destination.Add(segmentsToAdd);
            segmenty.Remove(segmentsToAdd);
        }

        public override List<Segment> SearchBy(Prostopadłościan box) {
            List<Segment> result = new List<Segment>();

            foreach (Segment seg in segmenty)
            {
                if (box.Contains(seg))
                {
                    result.Add(seg);
                }
            }
            return result;
        }

        public override List<Segment> SearchBy(Rectangle rect) {
            List<Segment> result = new List<Segment>();

            foreach (Segment seg in segmenty)
            {
                if (rect.Contains(seg))
                {
                    result.Add(seg);
                }
            }
            return result;
        }
        public override List<Trajektoria> SearchForIntersectingTrajectories(Prostopadłościan box) {
            List<Segment> przecinajace_seg = new List<Segment>();
            foreach (Segment seg in segmenty)
            {
                if (box.Intersects(seg))
                {
                    przecinajace_seg.Add(seg);
                }
            }

            List<Trajektoria> result = new List<Trajektoria>();
            foreach (Segment seg in przecinajace_seg)
            {
                result.Add(seg.Trajektoria);
            }
            return result;
        }
        public override List<Trajektoria> SearchForIntersectingTrajectories(Rectangle rect) {
            List<Segment> przecinajace_seg = new List<Segment>();
            foreach (Segment seg in segmenty)
            {
                if (rect.Intersects(seg))
                {
                    przecinajace_seg.Add(seg);
                }
            }

            List<Trajektoria> result = new List<Trajektoria>();
            foreach (Segment seg in przecinajace_seg)
            {
                result.Add(seg.Trajektoria);
            }
            return result;
        }
    }
}
