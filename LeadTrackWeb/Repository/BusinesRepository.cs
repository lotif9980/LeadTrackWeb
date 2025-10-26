using LeadTrackWeb.Data;
using LeadTrackWeb.Models;

namespace LeadTrackWeb.Repository
{
    public class BusinesRepository : IBusinesRepository
    {
        protected readonly Db _db;
        public BusinesRepository(Db db)
        {
            _db = db;
        }

       

        public IEnumerable<Busines> GetAll()
        {
            return _db.Business.ToList();
        }
        public string GenerateCode()
        {
            var lastBusinessCode=_db.Business.OrderByDescending(x=>x.Id).Select(x=>x.Code).FirstOrDefault();

            var newCode = "00001";
            if(!string.IsNullOrEmpty(lastBusinessCode)&& int.TryParse(lastBusinessCode,out int lastCode))
            {
                newCode = (lastCode + 1).ToString("D5");
            }
            return newCode;
        }
        public bool DuplicateCheck(string name)
        {
            return _db.Zones.Any(x => x.ZoneName == name);
        }

        public void Save(Busines busines)
        {
            _db.Business.Add(busines);
        }

        public Busines GetById(int id)
        {
            return _db.Business.Find(id);
        }

        public void Delete(int id)
        {
            var data = _db.Business.Find(id);
            _db.Business.Remove(data);
        }

        public void Update(Busines busines)
        {
           _db.Business.Update(busines);
        }

        public bool TransactionCheck(int id)
        {
            return _db.LeadCustomers.Any(x=>x.BusinessType == id);
        }
    }

}
