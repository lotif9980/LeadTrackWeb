using LeadTrackWeb.Models;

namespace LeadTrackWeb.ViewModel
{
    public class LeadCustomerVM
    {
        public int Id { get; set; }
        public string? Code {  get; set; }
        public string? BusinessName { get; set; }
        public string? PersonName { get; set; }
        public string? Phone { get; set; }
        public string? Address { get; set; }
        public string? Zone { get; set; }
        public string? BusinessType { get; set; }
        public string? Note { get; set; }
        public DateTime? CreatedDate { get; set; }
    }

    public class LeadCustomerSVM
    {
        public LeadCustomer LeadCustomer { get; set; }
        public IEnumerable<Busines> Busines { get; set; }
        public IEnumerable<Zone>Zones { get; set; }
    }
}
