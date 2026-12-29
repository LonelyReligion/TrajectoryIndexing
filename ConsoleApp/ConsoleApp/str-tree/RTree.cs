using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;
using ConsoleApp.klasy;

namespace ConsoleApp.STR
{
    public class RTree : RootHandler
    {
        public static Prostopadłościan ROOTMBR = new Prostopadłościan(14.07m, 49m, DateTime.MinValue, 24.09m, 54.5m, DateTime.MaxValue);

        private RNode root = new RLeaf(ROOTMBR);

        public RTree()
        {
        }

        public void Insert(Segment s)
        {
            root.Insert(s, new TreeWalker(this));
        }

        public RNode ProvideRoot()
        {
            return root;
        }

        public void UpdateRoot(RNode r)
        {
            root = r;
        }

        public List<Segment> SearchBy(Prostopadłościan prost)
        {
            return root.SearchBy(prost);
        }

        public List<Trajektoria> SearchBy(Prostopadłościan prost)
        {
            return root.SearchBy(prost);
        }

        public List<Trajektoria> SearchBy(Rectangle rect)
        {
            return root.SearchBy(x, y);
        }

    }


}
