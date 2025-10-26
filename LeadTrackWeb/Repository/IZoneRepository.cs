using LeadTrackWeb.Models;

namespace LeadTrackWeb.Repository
{
    public interface IZoneRepository
    {
        public IEnumerable<Zone> GetAll();
        public string GenerateCode();
        public void Save(Zone zone);
        public bool DuplicateCheck(string name);
        public void Delete(int id);
        public Zone GetById(int id);
        public void Update(Zone zone);
        public bool truncationCheck(int id);
    }
}
