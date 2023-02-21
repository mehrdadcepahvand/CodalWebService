namespace CustomerWebService.Models.Customer
{
    public class CustomerSatisfactionAnswerViewModel
    {
        public int Id { get; set; }
        public int? QuestionId { get; set; }
        public int? AnswerTypeId { get; set; }
        public string ContractNo { get; set; }
        public string ChangeDate { get; set; }
        public string Suggestion { get; set; }
    }
}