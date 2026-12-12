using System;

namespace CodalWebService.Models
{
	public class PreMappingLightViewModel
	{
		public int? CodeSheets { get; set; }
		public int? CodeTables { get; set; }
		public int? SheetCodeTables { get; set; }
		public int? MetaTableIdTables { get; set; }
		public int? MetaTableIdCells { get; set; }
		public int? MetaTableCodeCells { get; set; }
		public string Version { get; set; }
	}
}