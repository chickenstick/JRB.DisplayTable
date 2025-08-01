using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JRB.DisplayTable
{
    public class CellPadding
    {

        #region - Constructors -

        public CellPadding(int left, int right)
        {
            this.Left = left;
            this.Right = right;
        }

        public CellPadding()
            : this (1, 1)
        {
        }

        #endregion

        #region - Properties -

        public int Left { get; set; }
        public int Right { get; set; }

        public int TotalPadding => Left + Right;

        #endregion

    }
}
