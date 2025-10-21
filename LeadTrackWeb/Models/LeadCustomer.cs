using System.ComponentModel.DataAnnotations.Schema;

namespace LeadTrackWeb.Models
{
    public class LeadCustomer
    {
        public int Id { get; set; }
        public string? Code { get; set; }
        public string? BusinessName { get; set; }
        public string? PersonName { get; set; }
        public string? Phone { get; set; }
        public string? Address { get; set; }
        public int? ZoneId { get; set; }
        public int? BusinessType { get; set; }
        public string? Note { get; set; }

        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public DateTime CreatedDate {  get; set; }
    }
}
