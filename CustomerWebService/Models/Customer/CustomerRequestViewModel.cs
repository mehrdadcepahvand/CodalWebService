namespace CustomerWebService.Models.Customer
{
    public class CustomerRequestViewModel
    {
        public int RequestId { get; set; }
        public long CustomerId { get; set; }
        public int? RequestTypeId { get; set; }
        public int? ContractSAMTImportExportTypeId { get; set; }
        public string CreationDate { get; set; }
        public string InterestStatus { get; set; }
        public string MatchManagerReportToCeoDate { get; set; }
        public string MatchManagerReportDescription { get; set; }
        public int? CEOStatusTypeId { get; set; }
        public string CEOStatusDate { get; set; }
        public string CEODescription { get; set; }
        public int? CEODecisionTypeId { get; set; }
        public string CEODecisionDate { get; set; }
        public string NeedFeasability { get; set; }
        public string RankManagerReportToCeoDate { get; set; }
        public string RankManagerReportDescription { get; set; }
        public int? CEOFeasStatusTypeId { get; set; }
        public string CEOFeasStatusDate { get; set; }
        public string CEOFeasDescription { get; set; }
        public int? CEOFeasDecisionTypeId { get; set; }
        public string CEOFeasDecisionDate { get; set; }
        public int? HaveInstructionTypeId { get; set; }
        public string InstructionDate { get; set; }
        public string InstructionVersion { get; set; }
        public int? HaveTimeAndSourceTypeId { get; set; }
        public long? TotalSalary { get; set; }
        public int? ProfitPercent { get; set; }
        public int? OverloadPercent { get; set; }
        public long? TotalCost { get; set; }
        public long? RankingDeterminSugFee { get; set; }
        public long? RankMonitoringSugFee { get; set; }
        public long? StockRankingSugFee { get; set; }
        public long? ContractSugFee { get; set; }
        public int? RequestSubjectId { get; set; }
        public int? StaffNoForRequest { get; set; }
        public long? TurnOverForRequest { get; set; }
        public string ApplicantName { get; set; }
        public string ApplicantMobile { get; set; }
        public string RequestStatus { get; set; }
        public string RequestStatusDate { get; set; }
        public string RequestStatusBy { get; set; }
        public string RequestStatusComment { get; set; }
        public int? IndustryTypeId { get; set; }
        public string MainActDescr { get; set; }
        public long? Discount { get; set; }
        public string FinancialStatementYear { get; set; }
        public string ReferencedTo { get; set; }
        public string ReferencedBy { get; set; }
        public int RealLegalId { get; set; }
        public string StockFundMgrName { get; set; }
        public long? StockFundMgrNatId { get; set; }
        public string StockFundMgrRegNo { get; set; }
        public int? WhoSignFundOrFundMgr { get; set; }
        public string Gender { get; set; }
        public string Name { get; set; }
        public string LastName { get; set; }
        public string MobileNo { get; set; }
        public string RepEnterStaffSalary { get; set; }
    }
}