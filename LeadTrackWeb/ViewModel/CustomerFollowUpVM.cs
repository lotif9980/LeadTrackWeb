using LeadTrackWeb.Controllers;
using LeadTrackWeb.Enum;
using LeadTrackWeb.Models;
using Microsoft.AspNetCore.Http.Metadata;
using System.ComponentModel.DataAnnotations.Schema;

namespace LeadTrackWeb.ViewModel
{
    public class CustomerFollowUpVM
    {
        public int Id { get; set; }
        public int? CustomerId { get; set; }
        public string? CustomerCode {  get; set; }
        public string? BusinessType { get; set; }
        public string? BusinessName { get; set; }
        public string? PersonName { get; set; }
        public string? Phone {  get; set; }
        public DateTime? DiscussionDate { get; set; }
        public DateTime? NextFollowUpDate { get; set; }
        //public int? LeadStatus { get; set; }
        public LeadCustomerStatus LeadStatus { get; set; }
        public string? Notes { get; set; }
        public string? Remarks { get; set; }
    }

    public class CustomerFollowUpSVM
    {
        public LeadCustomerFollowUp LCFollowUp { get; set; }
        public IEnumerable<LeadCustomerVM> LeadCustomer {  get; set; }
    }
}
