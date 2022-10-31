namespace CustomerWebService.Models.Customer
{
    public class CustomerRequestSaleNoteViewModel
    {
        public int Id { get; set; }
        public string NoteDateTime { get; set; }
        public string UserID { get; set; }
        public string Description { get; set; }
        public int? RequestId { get; set; }
    }
}