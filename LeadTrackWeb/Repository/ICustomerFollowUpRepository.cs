using LeadTrackWeb.ViewModel;

namespace LeadTrackWeb.Repository
{
    public interface ICustomerFollowUpRepository
    {
        public IEnumerable<CustomerFollowUpVM> GetAll();
    }
}
