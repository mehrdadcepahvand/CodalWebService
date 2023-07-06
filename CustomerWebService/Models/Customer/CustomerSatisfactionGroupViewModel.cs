namespace CustomerWebService.Models.Customer
{
    public class CustomerSatisfactionGroupViewModel
    {
        public int Id { get; set; }
        public int? GroupId { get; set; }
        public int? QuestionId { get; set; }   
        public string ChangedBy { get; set; }
    }
}