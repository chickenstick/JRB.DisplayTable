using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using JRB.ConsoleUtilities;

namespace TestConsole
{
    internal class Planet : IColorCodedItem
    {

        public Planet(string name)
        {
            this.Name = name;
        }

        public string Name { get; set; }

        public ConsoleColor OutputColor => ConsoleColor.Blue;

        public string GetInitialDisplayText() => Name;

        public string GetSubsequentDisplayText() => Name;
    }
}
