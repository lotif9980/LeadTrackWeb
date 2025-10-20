using LeadTrackWeb.Data;
using LeadTrackWeb.Models;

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
    }
}
