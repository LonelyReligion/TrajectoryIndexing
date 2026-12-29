using ConsoleApp.klasy;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;


namespace ConsoleApp.STR
{

    abstract public class RNode
    {

        public static int MAX_ITEM_COUNT = 4;

        public Prostopadłościan mbb { get; }

        protected SpaceAggregate ostatni_agregat_powierzchniowy;

        //zwraca liczbe dzieci albo 0 jezeli to lisc
        public abstract int zwrocLiczbeDzieci();
        public RNode(decimal xmin, decimal ymin, DateTime zmin, decimal xmax, decimal ymax, DateTime zmax)
        {
            mbb = new Prostopadłościan(xmin, ymin, zmin, xmax, ymax, zmax);
        }

        public RNode(Prostopadłościan r)
        {
            mbb = r;
        }

        public abstract void Insert(Segment dev, TreeWalker adaptor);

        public virtual RBranch FindParent(RNode node)
        {
            return null;
        }

        public abstract void UpdateMBR();

        public abstract int EntriesCount();

        public abstract decimal Distance(int i, int j);

        public abstract RNode Clone();

        public abstract RNode MoveEntry(RNode destination, int index);

        public abstract RNode RemoveEntry(int index);

        public abstract (double, int) SpaceAggregate(Repo repository);

        public abstract void SplitEntries(RNode pNode, RNode kNode);

        abstract public List<Segment> SearchBy(Prostopadłościan box);
        abstract public List<Trajektoria> SearchForIntersectingTrajectories(Prostopadłościan box);
        abstract public List<Trajektoria> SearchForIntersectingTrajectories(Rectangle rect);
        abstract public Urzadzenie SearchBy(decimal x, decimal y);

        abstract public (List<int>, decimal, decimal) FindSpaceAggregate(Prostopadłościan rect);
    }
}
