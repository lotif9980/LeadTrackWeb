using LeadTrackWeb.Data;

namespace LeadTrackWeb.Repository
{
    public class UnitOfWork :IUnitofWork
    {
        protected readonly Db db;

        public IZoneRepository ZoneRepository { get; set; }
        public IBusinesRepository BusinesRepository {  get; set; }
        public ILeadCustomerRepository LeadCustomerRepository { get; set; }


        public int Complete()
        {
            return db.SaveChanges();
        }

        public void Dispose()
        {
            db.Dispose();
        }

        public UnitOfWork(Db db)
        {
            this.db = db;
            ZoneRepository = new ZoneRepository(db);
            BusinesRepository=new BusinesRepository(db);
            LeadCustomerRepository=new LeadCustomerRepository(db);

        }
    }
}
