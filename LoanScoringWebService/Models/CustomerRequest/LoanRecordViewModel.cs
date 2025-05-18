namespace LoanScoringWebService.Models
{
	public class LoanRecordViewModel
	{
		public long LoanRecordId { get; set; }
		public long? RequestId { get; set; }
		public int? LoanTypeId { get; set; }
		public string LoanDate { get; set; }
		public long? LoanAmount { get; set; }
		public int? MonthlyInstallment { get; set; }
		public int? MonthlyInstallmentPeriod { get; set; }
		public int? InstallmentNo { get; set; }
		public int? DelayedInstallmentNo { get; set; }
		public int? FutureInstallmentNo { get; set; }
	}
}