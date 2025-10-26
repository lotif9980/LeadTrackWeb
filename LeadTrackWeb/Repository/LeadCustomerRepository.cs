using LeadTrackWeb.Data;
using LeadTrackWeb.Models;
using LeadTrackWeb.ViewModel;

namespace LeadTrackWeb.Repository
{
    public class LeadCustomerRepository : ILeadCustomerRepository
    {
        protected readonly Db _db;
        public LeadCustomerRepository(Db db)
        {
            _db = db;
        }

       

        public IEnumerable<LeadCustomerVM> GetAll()
        {
            var data =(from lc in _db.LeadCustomers
                       join z in _db.Zones on lc.ZoneId equals z.Id
                       join b in _db.Business on lc.BusinessType equals b.Id
                       select new LeadCustomerVM
                       {
                           Id = lc.Id,
                           Code = lc.Code,
                           BusinessName = lc.BusinessName,
                           PersonName= lc.PersonName,
                           Phone=lc.Phone,
                           Address=lc.Address,
                           Zone=z.ZoneName,
                           BusinessType=b.BusinesName
                       }).ToList();
            return data;
        }

        public string GenerateCode()
        {
            var lastLeadCustomerCode=_db.LeadCustomers.OrderByDescending(x=>x.Id).Select(x=>x.Code).FirstOrDefault();
            var newCode = "00001";
            if(!string.IsNullOrEmpty(lastLeadCustomerCode) && int.TryParse(lastLeadCustomerCode,out int lastCode))
            {
                newCode = (lastCode + 1).ToString("D5");
            }

            return newCode;
        }

        public void Save(LeadCustomer leadCustomer)
        {
           _db.LeadCustomers.Add(leadCustomer);
        }

        public bool DuplicateCheck(string contatNo, int? id = null)
        {
            if (id.HasValue && id.Value > 0)
            {
                
                return _db.LeadCustomers.Any(x => x.Phone==contatNo && x.Id != id.Value);
            }
            else
            {
               
                return _db.LeadCustomers.Any(x => x.Phone == contatNo);
            }
          
        }

        public void Delete(int id)
        {
            var data = _db.LeadCustomers.Find(id);
            _db.LeadCustomers.Remove(data);
        }

        public bool TransactionCheck(int id)
        {
            return _db.LeadCustomerFollowUps.Any(x=>x.CustomerId==id);
        }

        public LeadCustomer GetById(int id)
        {
            return _db.LeadCustomers.Find(id);
        }

        public void Update(LeadCustomer customer)
        {
            _db.LeadCustomers.Update(customer);
        }
    }
}
