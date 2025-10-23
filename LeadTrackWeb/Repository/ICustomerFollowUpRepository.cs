using LeadTrackWeb.Models;
using LeadTrackWeb.ViewModel;

namespace LeadTrackWeb.Repository
{
    public interface ICustomerFollowUpRepository
    {
        public IEnumerable<CustomerFollowUpVM> GetAll();
        public void Save(LeadCustomerFollowUp leadCustomerFollowUp);
        public void Delete(int id);
        public LeadCustomerFollowUp GetById(int id);
    }
}
