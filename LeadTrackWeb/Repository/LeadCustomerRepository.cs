using LeadTrackWeb.Data;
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
    }
}
