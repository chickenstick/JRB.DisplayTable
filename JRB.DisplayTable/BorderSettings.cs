using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JRB.DisplayTable
{
    public class BorderSettings
    {

        #region - Constructors -

        public BorderSettings(char horizontalBorderCharacter, char verticalBorderCharacter, bool showOutsideHorizontalBorder, bool showOutsideVerticalBorder, bool showInsideHorizontalBorder,
            bool showInsideVerticalBorder)
        {
            this.HorizontalBorderCharacter = horizontalBorderCharacter;
            this.VerticalBorderCharacter = verticalBorderCharacter;
            this.ShowOutsideHorizontalBorder = showOutsideHorizontalBorder;
            this.ShowOutsideVerticalBorder = showOutsideVerticalBorder;
            this.ShowInsideHorizontalBorder = showInsideHorizontalBorder;
            this.ShowInsideVerticalBorder = showInsideVerticalBorder;
        }

        public BorderSettings()
            : this('-', '|', false, false, true, true)
        {
        }

        #endregion

        #region - Properties -

        public char HorizontalBorderCharacter { get; set; }
        public char VerticalBorderCharacter { get; set; }
        public bool ShowOutsideHorizontalBorder { get; set; }
        public bool ShowOutsideVerticalBorder { get; set; }
        public bool ShowInsideHorizontalBorder { get; set; }
        public bool ShowInsideVerticalBorder { get; set; }

        #endregion

    }
}
