using LeadTrackWeb.Data;

namespace LeadTrackWeb.Repository
{
    public class UnitOfWork :IUnitofWork
    {
        protected readonly Db _db;

        public IZoneRepository ZoneRepository { get; set; }
        public IBusinesRepository BusinesRepository {  get; set; }
        public ILeadCustomerRepository LeadCustomerRepository { get; set; }
        public ICustomerFollowUpRepository CustomerFollowUpRepository {  get; set; }


        public int Complete()
        {
            return _db.SaveChanges();
        }

        public void Dispose()
        {
            _db.Dispose();
        }

        public UnitOfWork
        (    Db db,
             IZoneRepository zoneRepository,
             IBusinesRepository businesRepository,
             ILeadCustomerRepository leadCustomerRepository,
             ICustomerFollowUpRepository customerFollowUpRepository
        )
        {
            _db = db;
            ZoneRepository = zoneRepository;
            BusinesRepository = businesRepository;
            LeadCustomerRepository = leadCustomerRepository;
            CustomerFollowUpRepository= customerFollowUpRepository;
        }
    }
}
