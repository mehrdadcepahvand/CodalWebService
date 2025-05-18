using System.Collections.Generic;

namespace LoanScoringWebService.Models
{
	public class CustomerRegisterViewModel
	{
		public CustomerViewModel Customer { get; set; }
		public CustomerRequestViewModel CustomerRequest { get; set; }
		public ContactViewModel Contact { get; set; }
		public List<EducationViewModel> Education { get; set; }
		public List<JobViewModel> Job { get; set; }
		public List<OtherIncomeViewModel> OtherIncome { get; set; }
		public List<LoanRecordViewModel> LoanRecord { get; set; }
		public RequestedLoanInfoViewModel RequestedLoanInfo { get; set; }
		public IranianScoringViewModel IranianScoring { get; set; }
	}
}