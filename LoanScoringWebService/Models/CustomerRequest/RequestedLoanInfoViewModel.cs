namespace LoanScoringWebService.Models
{
	public class RequestedLoanInfoViewModel
	{
		public long RequestedLoanInfoId { get; set; }
		public long? RequestId { get; set; }
		public long? RequestedLoanAmount { get; set; }
		public long? MaxMonthlyNewRepayCapacity { get; set; }
		public int? InstallmentNo { get; set; }
	}
}