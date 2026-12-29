using ConsoleApp.klasy;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using static System.Net.Mime.MediaTypeNames;

namespace ConsoleApp.STR
{
    public class RBranch : RNode
    {
        private List<RNode> children = new List<RNode>();

        public override int zwrocLiczbeDzieci()
        {
            return children.Count;
        }
        public RBranch(decimal xmin, decimal ymin, DateTime dtmin, decimal xmax, decimal ymax, DateTime dtmax) : base(xmin, ymin, dtmin, xmax, ymax, dtmax)
        {

        }

        public RBranch(Prostopadłościan r) : base(r)
        {

        }

        public void AddChild(RNode child)
        {
            children.Add(child);
        }

        public override int EntriesCount()
        {
            return children.Count;
        }

        public override RNode Clone()
        {
            //po wywołaniu tej fcji jest zaraz wywoływana UpdateMBR, która ustala wartości x y t
            //podane tutaj wartości nie mają znaczenia
            return new RBranch(0, 0, DateTime.MaxValue, 0, 0,  DateTime.MinValue);
        }

        public override RNode MoveEntry(RNode destination, int index)
        {
            RBranch dest = (RBranch)destination;
            dest.children.Add(children[index]);
            return this;
        }

        public override RNode RemoveEntry(int index)
        {
            children.RemoveAt(index);
            return this;
        }

        public RNode RemoveEntry(RNode child)
        {
            children.Remove(child);
            return this;
        }

        public override void Insert(Segment segment, TreeWalker adaptor)
        {
            foreach (var ch in children)
            {
                if (ch.mbb.Contains(segment))
                {
                    ch.Insert(segment, adaptor);
                    return;
                }
            }
            decimal minEnlargement = decimal.MaxValue;
            RNode minimal = null;

            foreach (var ch in children)
            {
                decimal enlargement = Math.Abs(ch.mbb.EnlargedBy(new Prostopadłościan(segment)).Area() - ch.mbb.Area());

                if (enlargement < minEnlargement)
                {
                    minEnlargement = enlargement;
                    minimal = ch;
                }
            }
            minimal.mbb.Enlarge(new Prostopadłościan(segment));
            minimal.Insert(segment, adaptor);
        }

        public override decimal Distance(int i, int j)
        {
            return children[i].mbb.Distance(children[j].mbb);
        }

        public void Add(RNode node)
        {
            children.Add(node);
        }

        public override RBranch FindParent(RNode node)
        {
            foreach (RNode ch in children)
            {
                if (ch == node)
                {
                    return this;
                }

                RBranch parent = ch.FindParent(node);
                if (parent != null)
                {
                    return parent;
                }
            }
            return null;
        }

        public override void SplitEntries(RNode pNode, RNode kNode)
        {
            decimal maxDiff = decimal.MinValue;
            RNode chToAdd = null;
            RBranch destination = (RBranch)pNode;

            foreach (RNode ch in children)
            {

                decimal distP = pNode.mbb.EnlargedBy(ch.mbb).Area() - pNode.mbb.Area();
                decimal distK = kNode.mbb.EnlargedBy(ch.mbb).Area() - kNode.mbb.Area();
                decimal diff = Math.Abs(distP - distK);

                if (diff > maxDiff)
                {
                    maxDiff = diff;
                    chToAdd = ch;
                    if (distP > distK)
                    {
                        destination = (RBranch)kNode;
                    }
                    else
                    {
                        destination = (RBranch)pNode;
                    }
                }
            }
            destination.Add(chToAdd);
            children.Remove(chToAdd);
        }

        public override void UpdateMBR()
        {
            mbb.XMin = decimal.MaxValue;
            mbb.YMin = decimal.MaxValue;
            mbb.ZMin = DateTime.MaxValue;

            mbb.XMax = decimal.MinValue;
            mbb.YMax = decimal.MinValue;
            mbb.ZMax = DateTime.MinValue;

            foreach (RNode ch in children)
            {
                mbb.XMin = Math.Min(mbb.XMin, ch.mbb.XMin);
                mbb.YMin = Math.Min(mbb.YMin, ch.mbb.YMin);
                mbb.ZMin = (mbb.ZMin < ch.mbb.ZMin ? mbb.ZMin : ch.mbb.ZMin); 

                mbb.XMax = Math.Max(mbb.XMax, ch.mbb.XMax);
                mbb.YMax = Math.Max(mbb.YMax, ch.mbb.YMax);
                mbb.ZMax = (mbb.ZMax > ch.mbb.ZMax ? mbb.ZMax : ch.mbb.ZMax);

            }
        }

        public override List<Segment> SearchBy(Rectangle rect)
        {
            List<Segment> result = new List<Segment>();

            foreach (RNode ch in children)
            {
                bool intersects = rect.Intersects(ch.mbb);
                bool contains = ch.mbb.Contains(rect);
                if (intersects || contains)
                {
                    result.AddRange(ch.SearchBy(rect));
                }
            }
            return result;
        }

        public override List<Segment> SearchBy(Prostopadłościan box)
        {
            List<Segment> result = new List<Segment>();

            foreach (RNode ch in children)
            {
                bool intersects = box.Intersects(ch.mbb);
                bool contains = ch.mbb.Contains(box);
                if ( intersects || contains )
                {
                    result.AddRange(ch.SearchBy(box));
                }
            }
            return result;
        }

        public override List<Trajektoria> SearchForIntersectingTrajectories(Prostopadłościan box)
        {
            List<Trajektoria> result = new List<Trajektoria>();

            foreach (RNode ch in children)
            {
                bool intersects = box.Intersects(ch.mbb);
                bool contains = ch.mbb.Contains(box);
                if (intersects || contains)
                {
                    result.AddRange(ch.SearchForIntersectingTrajectories(box));
                }
            }
            return result;
        }

        public override List<Trajektoria> SearchForIntersectingTrajectories(Rectangle rect)
        {
            List<Trajektoria> result = new List<Trajektoria>();

            foreach (RNode ch in children)
            {
                bool intersects = rect.Intersects(ch.mbb);
                bool contains = ch.mbb.Contains(rect);
                if (intersects || contains)
                {
                    result.AddRange(ch.SearchForIntersectingTrajectories(rect));
                }
            }
            return result;
        }
    }
}
