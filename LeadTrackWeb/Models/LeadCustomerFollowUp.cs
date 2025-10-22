using LeadTrackWeb.Enum;
using System.ComponentModel.DataAnnotations.Schema;

namespace LeadTrackWeb.Models
{
    public class LeadCustomerFollowUp
    {
        public int Id { get; set; }
        public int? CustomerId { get; set; }
        public DateTime? DiscussionDate { get; set; }
        public DateTime? NextFollowUpDate {  get; set; }
        //public int? LeadStatus {  get; set; }
        public LeadCustomerStatus LeadStatus { get; set; }
        public string? Notes { get; set; }

        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public DateTime CreateDate { get; set; }
        public string? Remarks {  get; set; }

    }
}
