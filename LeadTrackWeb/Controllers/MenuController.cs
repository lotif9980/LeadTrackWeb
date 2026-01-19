using LeadTrackWeb.Repository;
using Microsoft.AspNetCore.Mvc;

namespace LeadTrackWeb.Controllers
{
    public class MenuController : Controller
    {
        protected readonly IUnitofWork _unitofWork;
        public MenuController(IUnitofWork unitofwork)
        {
            _unitofWork = unitofwork;
        }


        public IActionResult Index()
        {
            var menus = _unitofWork.MenuRepository.GetActiveMenus();
            return View(menus);
        }
    }
}
