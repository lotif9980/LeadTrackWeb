using LeadTrackWeb.Models;

namespace LeadTrackWeb.Repository
{
    public interface IZoneRepository
    {
        public IEnumerable<Zone> GetAll();
        public string GenerateCode();
        public void Save(Zone zone);
        public bool DuplicateCheck(string name);
    }
}
