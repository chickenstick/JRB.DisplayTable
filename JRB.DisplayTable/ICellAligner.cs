using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using JRB.ConsoleUtilities;

namespace JRB.DisplayTable
{
    public interface ICellAligner
    {
        CellAlignmentEnum GetHeaderCellAlignment(int columnIndex, IColorCodedItem item);
        CellAlignmentEnum GetDataCellAlignment(int rowIndex, int columnIndex, IColorCodedItem item);
    }
}
