using OpenQA.Selenium;
using System.Collections;
using System.Collections.Generic;
using System.Linq;


namespace ARIDotNetCoreAutomationFrameWork.Helpers
{
    /// <summary>
    /// Perform HTML table operation
    /// </summary>
    public class HtmlTableHelper
    {
        private static List<TableDatacollection> _tableDatacollections;

        /// <summary>
        /// Read HTML table and store data in List<TableDatacollection> object
        /// </summary>
        /// <param name="table">HTML tabel element</param>
        /// <param name="numberOfRowsRequired">Number of rows to read</param>
        public static void ReadTable(IWebElement table, int numberOfRowsRequired=-1)
        {
            //Initialize the table
            _tableDatacollections = new List<TableDatacollection>();

            //Get all the columns from the table
            var columns = table.FindElements(By.TagName("th"));

            //Get all the rows
            var rows = table.FindElements(By.TagName("tr"));

            //Create row index
            int rowIndex = 0;
            foreach (var row in rows)
            {
                if (rowIndex == numberOfRowsRequired)
                    break;

                int colIndex = 0;

                var colDatas = row.FindElements(By.TagName("td"));
                //Store data only if it has value in row
                if (colDatas.Count != 0)
                    foreach (var colValue in colDatas)
                    {
                        _tableDatacollections.Add(new TableDatacollection
                        {
                            RowNumber = rowIndex,
                            ColumnName = columns[colIndex].Text != "" ?
                                         columns[colIndex].Text : colIndex.ToString(),
                            ColumnValue = colValue.Text,
                            ColumnSpecialValues = GetControl(colValue)
                        });

                        //Move to next column
                        colIndex++;
                    }
                rowIndex++;
            }
        }

        /// <summary>
        /// Retrieve HTML cell value (ColumnValue) from List<TableDatacollection> object
        /// </summary>
        /// <param name="rowNumber">HTML table row number</param>
        /// <param name="columnName">HTML table column name</param>
        /// <returns>HTML cell value</returns>
        public static string GetColumnValue(int rowNumber, string columnName)
        {
            string colvalue = (from e in _tableDatacollections
                               where e.ColumnName == columnName && e.RowNumber == rowNumber
                               select e.ColumnValue).SingleOrDefault();

            return colvalue;
        }

        /// <summary>
        /// Store all Hyperlink elements in ColumnSpecialValue object
        /// Store all Input elements in ColumnSpecialValue object
        /// </summary>
        /// <param name="columnValue">HTML table column element</param>
        /// <returns>ColumnSpecialValue object</returns>
        private static ColumnSpecialValue GetControl(IWebElement columnValue)
        {
            ColumnSpecialValue columnSpecialValue = null;
            //Check if the control has specfic tags like input/hyperlink etc
            if (columnValue.FindElements(By.TagName("a")).Count > 0)
            {
                columnSpecialValue = new ColumnSpecialValue
                {
                    ElementCollection = columnValue.FindElements(By.TagName("a")),
                    ControlType = "hyperLink"
                };
            }
            if (columnValue.FindElements(By.TagName("input")).Count > 0)
            {
                columnSpecialValue = new ColumnSpecialValue
                {
                    ElementCollection = columnValue.FindElements(By.TagName("input")),
                    ControlType = "input"
                };
            }

            return columnSpecialValue;
        }

        /// <summary>
        /// Code under development
        /// </summary>
        public static void PerformActionOnCell(string columnIndex, string refColumnName, string refColumnValue, string controlToOperate = null)
        {
            foreach (int rowNumber in GetDynamicRowNumber(refColumnName, refColumnValue))
            {
                var cell = (from e in _tableDatacollections
                            where e.ColumnName == columnIndex && e.RowNumber == rowNumber
                            select e.ColumnSpecialValues).SingleOrDefault();

                //Need to operate on those controls
                if (controlToOperate != null && cell != null)
                {
                    //Since based on the control type, the retriving of text changes
                    //created this kind of control
                    if (cell.ControlType == "hyperLink")
                    {
                        var returnedControl = (from c in cell.ElementCollection
                                               where c.Text == controlToOperate
                                               select c).SingleOrDefault();

                        //ToDo: Currenly only click is supported, future is not taken care here
                        returnedControl?.Click();
                    }
                    if (cell.ControlType == "input")
                    {
                        var returnedControl = (from c in cell.ElementCollection
                                               where c.GetAttribute("value") == controlToOperate
                                               select c).SingleOrDefault();

                        //ToDo: Currenly only click is supported, future is not taken care here
                        returnedControl?.Click();
                    }

                }
                else
                {
                    cell.ElementCollection?.First().Click();
                }
            }
        }

        /// <summary>
        /// Get next RowNumber in sequence from List<TableDatacollection> object
        /// </summary>
        /// <param name="columnName">HTML tabel column name</param>
        /// <param name="columnValue">HTML tabel cell value</param>
        /// <returns>IEnumerable object</returns>
        private static IEnumerable GetDynamicRowNumber(string columnName, string columnValue)
        {
            //dynamic row
            foreach (var table in _tableDatacollections)
            {
                if (table.ColumnName == columnName && table.ColumnValue == columnValue)
                    yield return table.RowNumber;
            }
        }


    }

    /// <summary>
    /// Store HTML table data
    /// </summary>
    public class TableDatacollection
    {
        public int RowNumber { get; set; }
        public string ColumnName { get; set; }
        public string ColumnValue { get; set; }
        public ColumnSpecialValue ColumnSpecialValues { get; set; }
    }

    /// <summary>
    /// Store collection of hyperlink or input elements from HTML table cell
    /// </summary>
    public class ColumnSpecialValue
    {
        public IEnumerable<IWebElement> ElementCollection { get; set; }
        public string ControlType { get; set; }
    }
}
