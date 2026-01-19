using LeadTrackWeb.Models;

namespace LeadTrackWeb.Repository
{
    public interface IMenuRepository
    {
        List<Menu> GetActiveMenus();
    }
}
