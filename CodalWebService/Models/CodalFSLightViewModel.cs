using System.Web.UI.WebControls;

namespace CodalWebService.Models
{
	public class CodalFSLightViewModel
	{
		public int TracingNo { get; set; }
		public int? CodeTables { get; set; }
		public int? RowSequenceCells { get; set; }
		public int? ColumnSequenceCells { get; set; }
		public string Value { get; set; }
		public int? IsConsolidated { get; set; }
		public int? IsAudited { get; set; }
		public decimal? ValueNumberType { get; set; } 
		public string Cell {  get; set; }
	}
}