using LeadTrackWeb.Data;
using LeadTrackWeb.Models;
using Microsoft.EntityFrameworkCore;

namespace LeadTrackWeb.Repository
{
    public class MenuRepository : IMenuRepository
    {
        protected readonly Db _db;

        public MenuRepository(Db db)
        {
            _db = db;
        }


        public List<Menu> GetActiveMenus()
        {
            return _db.Menus
                .Where(m => m.IsActive)
                .OrderBy(m => m.MenuOrder)
                .ToList();
        }


    }
}
