namespace LeadTrackWeb.Repository
{
    public interface IUnitofWork: IDisposable
    {
        IZoneRepository ZoneRepository { get; }
        IBusinesRepository BusinesRepository { get; }
        ILeadCustomerRepository LeadCustomerRepository { get; }


        int Complete();
    }
}
