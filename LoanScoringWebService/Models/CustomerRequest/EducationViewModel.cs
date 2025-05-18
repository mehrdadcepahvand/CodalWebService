namespace LoanScoringWebService.Models
{
	public class EducationViewModel
	{
		public long EducationId { get; set; }
		public long? RequestId { get; set; }
		public int? DegreeTypeId { get; set; }
		public string FieldOfStudy { get; set; }
		public string University { get; set; }
	}
}