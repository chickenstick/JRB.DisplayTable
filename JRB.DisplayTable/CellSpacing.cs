using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JRB.DisplayTable
{
    internal struct CellSpacing
    {

        #region - Constructor -

        public CellSpacing(int leftSideSpaces, int rightSideSpaces)
        {
            this.LeftSideSpaces = leftSideSpaces;
            this.RightSideSpaces = rightSideSpaces;
        }

        #endregion

        #region - Properties -

        public int LeftSideSpaces { get; private set; }
        public int RightSideSpaces { get; private set; }

        #endregion

    }
}
