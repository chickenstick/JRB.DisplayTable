using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using JRB.ConsoleUtilities;

namespace JRB.DisplayTable
{
    public class TableColumn
    {

        #region - Constructors -

        public TableColumn(IColorCodedItem value, CellPadding headerCellPadding, CellPadding dataCellPadding, ICellAligner cellAligner)
        {
            this.Value = value;
            this.HeaderCellPadding = headerCellPadding;
            this.DataCellPadding = dataCellPadding;
            this.CellAligner = cellAligner;
        }

        public TableColumn(IColorCodedItem value)
            : this(value, new CellPadding(), new CellPadding(), new DefaultCellAligner())
        {
        }

        #endregion

        #region - Properties -

        public IColorCodedItem Value { get; set; }
        public CellPadding HeaderCellPadding { get; set; }
        public CellPadding DataCellPadding { get; set; }
        public ICellAligner CellAligner { get; set; }

        #endregion

    }
}
