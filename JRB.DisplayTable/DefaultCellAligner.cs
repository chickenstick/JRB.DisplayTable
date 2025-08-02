using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using JRB.ConsoleUtilities;

namespace JRB.DisplayTable
{
    public class DefaultCellAligner : ICellAligner
    {

        #region - Constructors -

        public DefaultCellAligner(CellAlignmentEnum headerCellAlignment, CellAlignmentEnum dataCellAlignment)
        {
            this.HeaderCellAlignment = headerCellAlignment;
            this.DataCellAlignment = dataCellAlignment;
        }

        public DefaultCellAligner()
            : this(CellAlignmentEnum.Left, CellAlignmentEnum.Left)
        {
        }

        #endregion

        #region Properties -

        public CellAlignmentEnum HeaderCellAlignment { get; set; }
        public CellAlignmentEnum DataCellAlignment { get; set; }

        #endregion

        #region - Public Methods -

        public CellAlignmentEnum GetHeaderCellAlignment(int columnIndex, IColorCodedItem item) => HeaderCellAlignment;

        public virtual CellAlignmentEnum GetDataCellAlignment(int rowIndex, int columnIndex, IColorCodedItem item) => DataCellAlignment;

        #endregion

    }
}
