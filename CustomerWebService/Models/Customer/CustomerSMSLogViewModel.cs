namespace CustomerWebService.Models.Customer
{
    public class CustomerSMSLogViewModel
    {
        public int Id { get; set; }
        public string ContractNo { get; set; }
        public string ApplicantMobile { get; set; }
        public string SMSContent1 { get; set; }
        public string SMSContent2 { get; set; }
        public string SMSDate { get; set; }
        public string SMSTime { get; set; }
        public int? ActionTypeId { get; set; }
        public string Ret0 { get; set; }
        public string Ret1 { get; set; }
        public string UserId { get; set; }
        public int? RequestId { get; set; }
        public string Type { get; set; }
        public string Represent { get; set; }
        public string RepMobileNo { get; set; }
    }
}