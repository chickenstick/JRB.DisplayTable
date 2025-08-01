using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using JRB.ConsoleUtilities;

namespace TestConsole
{
    internal class BlankCell : IColorCodedItem
    {

        public BlankCell()
        {
        }

        public ConsoleColor OutputColor => ConsoleColor.Gray;

        public string GetInitialDisplayText() => "-";

        public string GetSubsequentDisplayText() => GetInitialDisplayText();

    }
}
