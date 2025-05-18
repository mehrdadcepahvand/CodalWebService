namespace LoanScoringWebService.Models
{
	public class JobViewModel
	{
		public long JobId { get; set; }
		public long? RequestId { get; set; }
		public int JobTitleId { get; set; }
		public long? Income { get; set; }
		public string Description { get; set; }
	}
}