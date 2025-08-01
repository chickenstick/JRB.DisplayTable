using System.Data;
using System.Runtime.InteropServices;
using System.Text;
using JRB.ConsoleUtilities;

namespace JRB.DisplayTable
{
    public class DisplayTable
    {

        #region - Fields -

        private readonly object _lock = new object();
        private readonly DataTable _internalTable;
        private readonly List<TableColumn> _headerRow;

        #endregion

        #region - Constructors -

        public DisplayTable(BorderSettings borderSettings)
        {
            this.BorderSettings = borderSettings;

            _internalTable = new DataTable();
            _headerRow = new List<TableColumn>();
        }

        public DisplayTable()
            : this (new BorderSettings())
        {
        }

        #endregion

        #region - Properties -

        public BorderSettings BorderSettings { get; set; }

        public int RowCount => _internalTable.Rows.Count;
        public int ColumnCount => _internalTable.Columns.Count;
        public IColorCodedItem? this[int rowIndex, int columnIndex]
        {
            get
            {
                ValidateIndices(rowIndex, columnIndex);
                return _internalTable.Rows[rowIndex][columnIndex] as IColorCodedItem;
            }
            set
            {
                ValidateIndices(rowIndex, columnIndex);
                _internalTable.Rows[rowIndex][columnIndex] = value;
            }
        }

        #endregion

        #region - Public Methods -

        public IEnumerable<TableColumn> EnumerateColumnHeaders()
        {
            lock (_lock)
            {
                return _headerRow.AsEnumerable();
            }
        }

        public int AddColumn(TableColumn column)
        {
            lock (_lock)
            {
                string text = column.Value.GetInitialDisplayText();
                _internalTable.Columns.Add(new DataColumn(text, typeof(IColorCodedItem)));

                _headerRow.Add(column);

                return _headerRow.Count - 1;
            }
        }

        public void RemoveColumnAt(int index)
        {
            lock (_lock)
            {
                _internalTable.Columns.RemoveAt(index);
                _headerRow.RemoveAt(index);
            }
        }

        public TableColumn GetColumnAt(int index)
        {
            lock (_lock)
            {
                return _headerRow[index];
            }
        }

        public IEnumerable<DataRow> EnumerateDataRows()
        {
            lock (_lock)
            {
                foreach (DataRow row in _internalTable.Rows)
                    yield return row;
            }
        }

        public void AddRowItems(IList<IColorCodedItem> items)
        {
            lock (_lock)
            {
                DataRow row = _internalTable.NewRow();
                for (int i = 0; i < items.Count; i++)
                {
                    row[i] = items[i];
                }
                _internalTable.Rows.Add(row);
            }
        }

        public void RemoveRowAt(int index)
        {
            lock (_lock)
            {
                _internalTable.Rows.RemoveAt(index);
            }
        }

        public void Display()
        {
            lock (_lock)
            {
                // Write top outside border
                WriteOutsideRowBorder();

                // Write header row
                WriteHeaderRow();
                WriteInsideRowBorder();

                // Write data rows
                int rowIndexStillInsideTable = RowCount - 1;
                for (int rowIndex = 0; rowIndex < RowCount; rowIndex++)
                {
                    WriteDataRow(_internalTable.Rows[rowIndex]);

                    if (rowIndex < rowIndexStillInsideTable)
                    {
                        WriteInsideRowBorder();
                    }
                }

                // Write bottom outside border
                WriteOutsideRowBorder();
            }
        }

        #endregion

        #region - Private Methods -

        private void ValidateIndices(int rowIndex, int columnIndex)
        {
            if (rowIndex >= RowCount)
            {
                throw new IndexOutOfRangeException($"Row index {rowIndex} out of range.  Total number of rows is {RowCount}.");
            }
            if (columnIndex >= ColumnCount)
            {
                throw new IndexOutOfRangeException($"Column index {columnIndex} out of range.  Total number of columns is {ColumnCount}.");
            }
        }

        private int GetTableWidth()
        {
            int width = (BorderSettings.ShowOutsideVerticalBorder ? 2 : 0) + (BorderSettings.ShowInsideVerticalBorder ? (ColumnCount - 1) : 0);
            for (int columnIndex = 0; columnIndex < ColumnCount; columnIndex++)
            {
                width += GetColumnMaxWidth(columnIndex);
            }
            return width;
        }

        private int GetColumnMaxWidth(int columnIndex)
        {
            int maxWidth = this[0, columnIndex]?.GetInitialDisplayText().Length ?? 0;
            maxWidth += _headerRow[columnIndex].HeaderCellPadding.TotalPadding;

            int dataCellPadding = _headerRow[columnIndex].DataCellPadding.TotalPadding;
            for (int rowIndex = 1; rowIndex < RowCount; rowIndex++)
            {
                int width = this[rowIndex, columnIndex]?.GetInitialDisplayText().Length ?? 0;
                width += dataCellPadding;

                if (width > maxWidth)
                {
                    maxWidth = width;
                }
            }

            return maxWidth;
        }

        private void WriteOutsideRowBorder()
        {
            if (BorderSettings.ShowOutsideHorizontalBorder)
                WriteRowBorder();
        }

        private void WriteInsideRowBorder()
        {
            if (BorderSettings.ShowInsideHorizontalBorder)
                WriteRowBorder();
        }

        private void WriteRowBorder()
        {
            if (BorderSettings.ShowOutsideVerticalBorder)
            {
                Console.Write(BorderSettings.VerticalBorderCharacter);
            }

            int indexStillInsideTable = ColumnCount - 1;
            for (int columnIndex = 0; columnIndex < ColumnCount; columnIndex++)
            {
                int columnWidth = GetColumnMaxWidth(columnIndex);
                Console.Write(new string(BorderSettings.HorizontalBorderCharacter, columnWidth));

                if (BorderSettings.ShowInsideVerticalBorder && columnIndex < indexStillInsideTable)
                {
                    Console.Write(BorderSettings.VerticalBorderCharacter);
                }
            }

            if (BorderSettings.ShowOutsideVerticalBorder)
            {
                Console.Write(BorderSettings.VerticalBorderCharacter);
            }

            Console.WriteLine();
        }

        private void WriteHeaderRow()
        {
            if (BorderSettings.ShowOutsideVerticalBorder)
            {
                Console.Write(BorderSettings.VerticalBorderCharacter);
            }

            int indexStillInsideTable = ColumnCount - 1;
            for (int columnIndex = 0; columnIndex < ColumnCount; columnIndex++)
            {
                TableColumn tableColumn = _headerRow[columnIndex];
                IColorCodedItem item = tableColumn.Value;
                string text = item.GetInitialDisplayText();
                CellSpacing cellSpacing = GetCellSpacing(columnIndex, text, RowType.Header);

                if (cellSpacing.LeftSideSpaces > 0)
                {
                    Console.Write(new string(' ', cellSpacing.LeftSideSpaces));
                }

                Console.Write("{0}", item);

                if (cellSpacing.RightSideSpaces > 0)
                {
                    Console.Write(new string(' ', cellSpacing.RightSideSpaces));
                }

                if (BorderSettings.ShowInsideVerticalBorder && columnIndex < indexStillInsideTable)
                {
                    Console.Write(BorderSettings.VerticalBorderCharacter);
                }
            }

            if (BorderSettings.ShowOutsideVerticalBorder)
            {
                Console.Write(BorderSettings.VerticalBorderCharacter);
            }

            Console.WriteLine();
        }

        private void WriteDataRow(DataRow row)
        {
            if (BorderSettings.ShowOutsideVerticalBorder)
            {
                Console.Write(BorderSettings.VerticalBorderCharacter);
            }

            int indexStillInsideTable = ColumnCount - 1;
            for (int columnIndex = 0; columnIndex < ColumnCount; columnIndex++)
            {
                IColorCodedItem item = (IColorCodedItem)row[columnIndex];
                string text = item.GetInitialDisplayText();
                CellSpacing cellSpacing = GetCellSpacing(columnIndex, text, RowType.Data);

                if (cellSpacing.LeftSideSpaces > 0)
                {
                    Console.Write(new string(' ', cellSpacing.LeftSideSpaces));
                }

                Console.Write("{0}", item);

                if (cellSpacing.RightSideSpaces > 0)
                {
                    Console.Write(new string(' ', cellSpacing.RightSideSpaces));
                }

                if (BorderSettings.ShowInsideVerticalBorder && columnIndex < indexStillInsideTable)
                {
                    Console.Write(BorderSettings.VerticalBorderCharacter);
                }
            }

            if (BorderSettings.ShowOutsideVerticalBorder)
            {
                Console.Write(BorderSettings.VerticalBorderCharacter);
            }

            Console.WriteLine();
        }

        private CellSpacing GetCellSpacing(int columnIndex, string text, RowType rowType)
        {
            CellAlignmentEnum cellAlignment = GetCellAlignment(columnIndex, rowType);
            switch (cellAlignment)
            {
                case CellAlignmentEnum.Left:
                    return GetLeftAlignedCellSpacing(columnIndex, text, rowType);
                case CellAlignmentEnum.Center:
                    return GetCenterAlignedCellSpacing(columnIndex, text, rowType);
                case CellAlignmentEnum.Right:
                    return GetRightAlignedCellSpacing(columnIndex, text, rowType);
                default:
                    throw new InvalidOperationException($"Found invalid alignment '{cellAlignment}' for {nameof(RowType)} of '{rowType}' at {nameof(columnIndex)} {columnIndex}.");
            }
        }

        private CellSpacing GetLeftAlignedCellSpacing(int columnIndex, string text, RowType rowType)
        {
            CellPadding cellPadding = GetCellPadding(columnIndex, rowType);
            int leftSideSpaces = cellPadding.Left;
            int rightSideSpaces = GetColumnMaxWidth(columnIndex) - text.Length - leftSideSpaces;
            return new CellSpacing(leftSideSpaces, rightSideSpaces);
        }

        private CellSpacing GetCenterAlignedCellSpacing(int columnIndex, string text, RowType rowType)
        {
            int extraSpaces = GetColumnMaxWidth(columnIndex) - text.Length;
            int half = extraSpaces / 2;
            int modulo = extraSpaces % 2;
            int leftSideSpaces = half;
            int rightSideSpaces = half;

            if (modulo > 0)
            {
                rightSideSpaces += modulo;
            }

            return new CellSpacing(leftSideSpaces, rightSideSpaces);
        }

        private CellSpacing GetRightAlignedCellSpacing(int columnIndex, string text, RowType rowType)
        {
            CellPadding cellPadding = GetCellPadding(columnIndex, rowType);
            int rightSideSpaces = cellPadding.Right;
            int leftSideSpaces = GetColumnMaxWidth(columnIndex) - text.Length - rightSideSpaces;
            return new CellSpacing(leftSideSpaces, rightSideSpaces);
        }

        private CellPadding GetCellPadding(int columnIndex, RowType rowType)
        {
            switch (rowType)
            {
                case RowType.Header:
                    return _headerRow[columnIndex].HeaderCellPadding;
                case RowType.Data:
                    return _headerRow[columnIndex].DataCellPadding;
                default:
                    throw new ArgumentOutOfRangeException(nameof(rowType));
            }
        }

        private CellAlignmentEnum GetCellAlignment(int columnIndex, RowType rowType)
        {
            switch (rowType)
            {
                case RowType.Header:
                    return _headerRow[columnIndex].HeaderCellAlignment;
                case RowType.Data:
                    return _headerRow[columnIndex].DataCellAlignment;
                default:
                    throw new ArgumentOutOfRangeException(nameof(rowType));
            }
        }

        #endregion

        #region - Nested Types -

        private enum RowType
        {
            Header,
            Data
        }

        #endregion

    }
}
