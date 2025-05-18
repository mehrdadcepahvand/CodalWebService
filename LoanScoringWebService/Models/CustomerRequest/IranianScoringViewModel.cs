namespace LoanScoringWebService.Models
{
	public class IranianScoringViewModel
	{
		public long IranianScoringId { get; set; }
		public long? RequestId { get; set; }
		public int? CreditScore { get; set; }
		public string CreditRate { get; set; }
		public string ScoreCreditDate { get; set; }
		public int? AdjustIncome { get; set; }
	}
}