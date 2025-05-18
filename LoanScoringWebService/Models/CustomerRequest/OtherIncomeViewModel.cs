namespace LoanScoringWebService.Models
{
	public class OtherIncomeViewModel
	{
		public long OtherIncomeId { get; set; }
		public long? RequestId { get; set; }
		public string IncomeSource { get; set; }
		public long? Income { get; set; }
		public string Description { get; set; }
	}
}