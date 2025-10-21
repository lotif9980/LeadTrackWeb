using LeadTrackWeb.Models;
using LeadTrackWeb.ViewModel;

namespace LeadTrackWeb.Repository
{
    public interface ILeadCustomerRepository
    {
        public IEnumerable<LeadCustomerVM> GetAll();
        public string GenerateCode();
        public void Save(LeadCustomer leadCustomer);

    }
}
