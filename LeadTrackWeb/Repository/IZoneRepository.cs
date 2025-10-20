using LeadTrackWeb.Models;

namespace LeadTrackWeb.Repository
{
    public interface IZoneRepository
    {
        public IEnumerable<Zone> GetAll();
    }
}
