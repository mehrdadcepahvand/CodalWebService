using System;

namespace LoanScoringWebService.Models
{
	public class CustomerRequestViewModel
    {
		public long RequestId { get; set; }
		public string CustomerId { get; set; }
		public string RequestDate { get; set; }
		public int MaritalStatusTypeId { get; set; }
		public int? ChildrenNo { get; set; }
		public int? DependentsNo { get; set; }
		public string CellPhoneNo { get; set; }	
		public string Email { get; set; }
	}
}