using LeadTrackWeb.Data;
using LeadTrackWeb.Models;
using System.Net.Http.Headers;

namespace LeadTrackWeb.Repository
{
    public class ZoneRepository:IZoneRepository
    {
        protected readonly Db _db;
        public ZoneRepository(Db db)
        {
            _db = db;
        }

        public IEnumerable<Zone> GetAll()
        {
           return  _db.Zones.ToList();
        }

        public string GenerateCode()
        {
           var lastZoneCode=_db.Zones.OrderByDescending(x=>x.Id).Select(x=>x.Code).FirstOrDefault();
            string newCode = "00001";

            if(!string.IsNullOrEmpty(lastZoneCode) && int.TryParse(lastZoneCode, out int lastCode))
            {
                newCode = (lastCode + 1).ToString("D5");
            };
            return newCode;
        }

        public bool DuplicateCheck(string name)
        {
            return _db.Zones.Any(x=>x.ZoneName== name);
        }
        public void Save(Zone zone)
        {
            _db.Zones.Add(zone);
        }

        public void Delete(int id)
        {
            var data = _db.Zones.Find(id);
            _db.Zones.Remove(data);
        }

        public Zone GetById(int id)
        {
            return _db.Zones.Find(id);
        }

        public void Update(Zone zone)
        {
            _db.Zones.Update(zone);
        }

        public bool truncationCheck(int id)
        {
            return _db.LeadCustomers.Any(x=>x.ZoneId==id);
        }
    }
}
