using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp.klasy
{
    public class Segment
    {
        public Punkt poczatek { get; set; }
        public Punkt koniec { get; set; }

        public virtual Trajektoria Trajektoria { get; set; }
    }
}
