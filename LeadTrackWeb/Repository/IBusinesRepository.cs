using LeadTrackWeb.Data;
using LeadTrackWeb.Models;

namespace LeadTrackWeb.Repository
{
    public interface IBusinesRepository
    {
        public IEnumerable<Busines> GetAll();
        public string GenerateCode();
        public bool DuplicateCheck(string name);
        public void Save(Busines busines);
        public Busines GetById(int id);
        public void Delete(int id);
        public void Update(Busines busines);
        public bool TransactionCheck(int id);
       
    }
}
