using LeadTrackWeb.Helpers;
using LeadTrackWeb.Repository;
using Microsoft.AspNetCore.Mvc;

namespace LeadTrackWeb.Controllers
{
    public class CustomerFollowUpController : Controller
    {
        protected readonly IUnitofWork _unitofWork;
        public CustomerFollowUpController(IUnitofWork unitofWork)
        {
            _unitofWork = unitofWork;
        }


        public IActionResult Index(int page=1, int pageSize=10)
        {
            var data=_unitofWork.CustomerFollowUpRepository.GetAll()
                    .OrderByDescending(x=>x.Id)
                    .AsQueryable()
                    .ToPagedList(page, pageSize);
            return View(data);
        }
    }
}
