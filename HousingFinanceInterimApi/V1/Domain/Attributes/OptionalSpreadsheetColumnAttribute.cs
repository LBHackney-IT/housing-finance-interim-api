using System;

namespace HousingFinanceInterimApi.V1.Domain.Attributes
{
    /// <summary>
    /// Marks a <c>[JsonProperty]</c> field as legitimately absent from some spreadsheets.
    /// The spreadsheet heading check in <c>GoogleClientService.ReadSheetToEntitiesAsync</c> skips these.
    /// </summary>
    [AttributeUsage(AttributeTargets.Property)]
    public class OptionalSpreadsheetColumnAttribute : Attribute { }
}
