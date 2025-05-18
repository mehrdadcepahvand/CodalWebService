namespace LoanScoringWebService.Models
{
	public class ContactViewModel
	{
		public long ContactId { get; set; }
		public long? RequestId { get; set; }
		public string Province { get; set; }
		public string City { get; set; }
		public string Village { get; set; }
		public string PostCode { get; set; }
		public int OwnershipTypeId { get; set; }
	}
}