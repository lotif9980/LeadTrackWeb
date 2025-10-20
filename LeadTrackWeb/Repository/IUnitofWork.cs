namespace LeadTrackWeb.Repository
{
    public interface IUnitofWork: IDisposable
    {
        IZoneRepository ZoneRepository { get; }


        int Complete();
    }
}
