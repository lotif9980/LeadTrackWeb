using LeadTrackWeb.Helpers;
using LeadTrackWeb.Repository;
using Microsoft.AspNetCore.Mvc;

namespace LeadTrackWeb.Controllers
{
    public class ZoneController : Controller
    {
        protected readonly IUnitofWork _unitofWork;
        public ZoneController(IUnitofWork unitofwork)
        {
            _unitofWork = unitofwork;
        }


        public IActionResult Index(int page=1, int pageSize=10)
        {
            var zone=_unitofWork.ZoneRepository.GetAll()
                    .OrderBy(x=>x.Id)
                    .AsQueryable()
                    .ToPagedList(page,pageSize);
            return View(zone);
        }
    }
}
