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

        public TableColumn(IColorCodedItem value, CellPadding headerCellPadding, CellAlignmentEnum headerCellAlignment, CellPadding dataCellPadding, CellAlignmentEnum dataCellAlignment)
        {
            this.Value = value;
            this.HeaderCellPadding = headerCellPadding;
            this.HeaderCellAlignment = headerCellAlignment;
            this.DataCellPadding = dataCellPadding;
            this.DataCellAlignment = dataCellAlignment;
        }

        public TableColumn(IColorCodedItem value)
            : this(value, new CellPadding(), CellAlignmentEnum.Left, new CellPadding(), CellAlignmentEnum.Left)
        {
        }

        #endregion

        #region - Properties -

        public IColorCodedItem Value { get; set; }
        public CellPadding HeaderCellPadding { get; set; }
        public CellAlignmentEnum HeaderCellAlignment { get; set; }
        public CellPadding DataCellPadding { get; set; }
        public CellAlignmentEnum DataCellAlignment { get; set; }

        #endregion

    }
}
