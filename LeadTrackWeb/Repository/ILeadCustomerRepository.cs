using LeadTrackWeb.Models;
using LeadTrackWeb.ViewModel;

namespace LeadTrackWeb.Repository
{
    public interface ILeadCustomerRepository
    {
        public IEnumerable<LeadCustomerVM> GetAll();
        public string GenerateCode();
        public void Save(LeadCustomer leadCustomer);
        public bool DuplicateCheck(string contatNo, int? id = null);
        public void Delete(int id);
        public bool TransactionCheck(int id);
        public LeadCustomer GetById(int id);
        public void Update(LeadCustomer customer);

    }
}
