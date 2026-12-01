using System;

namespace HousingFinanceInterimApi.V1.Exceptions
{
    /// <summary>
    /// Thrown when a spreadsheet is missing one or more required column headings.
    /// This is a data/configuration problem: retrying can never succeed.
    /// </summary>
    public class MissingSpreadsheetHeadingsException : Exception
    {
        public MissingSpreadsheetHeadingsException(string message) : base(message) { }
    }
}
