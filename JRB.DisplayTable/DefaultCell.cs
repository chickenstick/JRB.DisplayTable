using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using JRB.ConsoleUtilities;

namespace JRB.DisplayTable
{
    public class DefaultCell : IColorCodedItem
    {

        #region - Constructor -

        public DefaultCell(string displayText, ConsoleColor outputColor)
        {
            this.DisplayText = displayText;
            this.OutputColor = outputColor;
        }

        #endregion

        #region - Properties -

        public string DisplayText { get; init; }
        public ConsoleColor OutputColor { get; init; }

        #endregion

        #region - Public Methods -

        public string GetInitialDisplayText() => DisplayText;

        public string GetSubsequentDisplayText() => GetInitialDisplayText();

        #endregion

    }
}
