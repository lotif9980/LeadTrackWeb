using LeadTrackWeb.Data;
using LeadTrackWeb.Models;
using LeadTrackWeb.ViewModel;

namespace LeadTrackWeb.Repository
{
    public class CustomerFollowUpRepository : ICustomerFollowUpRepository
    {
        protected readonly Db _db;
        public CustomerFollowUpRepository(Db db)
        {
            _db = db;
        }

      

        public IEnumerable<CustomerFollowUpVM> GetAll()
        {
            var data = (from lead in _db.LeadCustomerFollowUps
                        join lc in _db.LeadCustomers on lead.CustomerId equals lc.Id
                        join bt in _db.Business on lc.BusinessType equals bt.Id
                        select new CustomerFollowUpVM
                        {
                          Id=lead.Id,
                          CustomerCode=lc.Code,
                          BusinessName = lc.BusinessName,
                          BusinessType=bt.BusinesName,
                          PersonName= lc.PersonName,
                          Phone=lc.Phone,
                          DiscussionDate =lead.DiscussionDate,
                          NextFollowUpDate= (DateTime)lead.NextFollowUpDate,
                          LeadStatus=lead.LeadStatus,
                          CustomerId=lead.CustomerId,
                          Remarks=lead.Remarks
                        }).ToList();

            return data;
        }

        public void Save(LeadCustomerFollowUp leadCustomerFollowUp)
        {
           _db.LeadCustomerFollowUps.Add(leadCustomerFollowUp);
        }


        public void Delete(int id)
        {
            var data = _db.LeadCustomerFollowUps.Find(id);
            _db.LeadCustomerFollowUps.Remove(data);
        }

        public LeadCustomerFollowUp GetById(int id)
        {
            return _db.LeadCustomerFollowUps.Find(id);
        }
    }
}
