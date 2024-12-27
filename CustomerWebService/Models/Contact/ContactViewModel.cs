namespace CustomerWebService.Models
{
    public class ContactViewModel
    {
        public int ContactId { get; set; }
        public int RequestId { get; set; }
        public long CustomerId { get; set; }
        public int ContactTypeId { get; set; }
        public string Address { get; set; }
        public string Phone { get; set; }
        public string WebSite { get; set; }
        public string Email { get; set; }
        public string Represent { get; set; }
        public string RepMobileNo { get; set; }
        public string RepOldMobileNo { get; set; }
        public string RepPhone { get; set; }        
        public string PostCode { get; set; }
        public string Province { get; set; }
        public string City { get; set; }
        public string CusNatCode { get; set; }
	}
}