namespace CodalWebService.Models
{
	public class CompanyCodalFSLightViewModel
	{
		public int Id { get; set; }
		public string CustomerId { get; set; }
		public string LastName { get; set; }
		public string EndingTo { get; set; }
		public int? IsAudited { get; set; }
		public int? IsConsolidated { get; set; }
		public int? CodeTables { get; set; }
		public string TitleEnTables { get; set; }
		public string TitleFaTables { get; set; }
		public int? TracingNo { get; set; }
		public int? CodeSheets { get; set; }
		public int? SheetCodeTables { get; set; }
		public int? MetaTableIdTables { get; set; }
		public int? MetaTableIdCells { get; set; }
		public int? MetaTableCodeCells { get; set; }
		public string Title {  get; set; }
		public int? SubCo {  get; set; }
	}
}