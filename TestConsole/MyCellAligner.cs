using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using JRB.ConsoleUtilities;
using JRB.DisplayTable;

namespace TestConsole
{
    internal class MyCellAligner : ICellAligner
    {

        public MyCellAligner()
        {
        }

        public CellAlignmentEnum GetHeaderCellAlignment(int columnIndex, IColorCodedItem item) => CellAlignmentEnum.Left;

        public CellAlignmentEnum GetDataCellAlignment(int rowIndex, int columnIndex, IColorCodedItem item)
        {
            if (item is BlankCell)
            {
                return CellAlignmentEnum.Center;
            }
            else
            {
                return CellAlignmentEnum.Right;
            }
        }

    }
}
