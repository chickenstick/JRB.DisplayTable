using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using JRB.ConsoleUtilities;
using JRB.DisplayTable;

namespace TestConsole
{
    internal class BlankCell : DefaultCell
    {

        public BlankCell()
            : base("-", ConsoleColor.Gray)
        {
        }

    }
}
