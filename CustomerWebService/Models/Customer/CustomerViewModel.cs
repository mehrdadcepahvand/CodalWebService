namespace CustomerWebService.Models.Customer
{
    public class CustomerViewModel
    {
        public long CustomerId { get; set;}        
        public string Name { get; set; }
        public string LastName { get; set; }
        public string RegNumber { get; set; }
        public string StockRegNumber { get; set; }
        public string EconomicCode { get; set; }
        public int CustomerTypeId { get; set; }
        public int FundTypeId { get; set; }
        public string RealLegal { get; set; }
        public int RealLegalId { get; set; }
        public string RegLocation { get; set;}
        public string StabDate { get; set; }
        public string MainActDescr { get; set; }
        public string IndustryAct { get; set; }
        public int StaffNo { get; set; }
        public string CEOName { get; set; }
        public string InterestStatus { get; set; }
        public string ExternalUserId { get; set; }
        public string BirthDate { get; set; }
        public string Gender { get; set; }
        public int? IndustryTypeId { get; set; }
    }
}