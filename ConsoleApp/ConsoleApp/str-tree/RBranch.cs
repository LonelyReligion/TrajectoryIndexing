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
        public RBranch(decimal xmin, decimal ymin, decimal xmax, decimal ymax) : base(xmin, ymin, xmax, ymax)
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
            return new RBranch(0, 0, 0, 0);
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
            mbb.XMax = decimal.MinValue;
            mbb.YMax = decimal.MinValue;

            foreach (RNode ch in children)
            {
                mbb.XMin = Math.Min(mbb.XMin, ch.mbb.XMin);
                mbb.YMin = Math.Min(mbb.YMin, ch.mbb.YMin);
                mbb.XMax = Math.Max(mbb.XMax, ch.mbb.XMax);
                mbb.YMax = Math.Max(mbb.YMax, ch.mbb.YMax);
            }
        }

        public override List<Segment> SearchBy(Prostopadłościan rect)
        {
            List<Urzadzenie> result = new List<Urzadzenie>();

            foreach (RNode ch in children)
            {
                if(ch.mbb.YMin == 52.00m && ch.mbb.YMax == 52.00m)
                {
                    ;
                }
                bool intersects = rect.Intersects(ch.mbb);
                bool contains = ch.mbb.Contains(rect);
                if ( intersects || contains )
                {
                    result.AddRange(ch.SearchBy(rect));
                }
            }
            return result;
        }

        public override List<Trajektoria> SearchBy(Prostopadłościan rect)
        {
            List<Urzadzenie> result = new List<Urzadzenie>();

            foreach (RNode ch in children)
            {
                if (ch.mbb.YMin == 52.00m && ch.mbb.YMax == 52.00m)
                {
                    ;
                }
                bool intersects = rect.Intersects(ch.mbb);
                bool contains = ch.mbb.Contains(rect);
                if (intersects || contains)
                {
                    result.AddRange(ch.SearchBy(rect));
                }
            }
            return result;
        }

        public override List<Trajektoria> SearchBy(Rectangle rect)
        {
            List<Urzadzenie> result = new List<Urzadzenie>();

            foreach (RNode ch in children)
            {
                if (ch.mbb.YMin == 52.00m && ch.mbb.YMax == 52.00m)
                {
                    ;
                }
                bool intersects = rect.Intersects(ch.mbb);
                bool contains = ch.mbb.Contains(rect);
                if (intersects || contains)
                {
                    result.AddRange(ch.SearchBy(rect));
                }
            }
            return result;
        }
    }
}
