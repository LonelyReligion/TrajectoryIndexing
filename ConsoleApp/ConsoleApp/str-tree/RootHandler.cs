using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp.STR
{
    public interface RootHandler
    {
        RNode ProvideRoot();

        void UpdateRoot(RNode root);
    }
}
