using LeadTrackWeb.Helpers;
using LeadTrackWeb.Repository;
using LeadTrackWeb.ViewModel;
using Microsoft.AspNetCore.Mvc;

namespace LeadTrackWeb.Controllers
{
    public class LeadCustomerController : Controller
    {
        protected readonly IUnitofWork _unitofWork;
        public LeadCustomerController(IUnitofWork unitofwork)
        {
            _unitofWork = unitofwork;
        }


        public IActionResult Index(int page=1, int pageSize=10)
        {
            var data =_unitofWork.LeadCustomerRepository.GetAll()
                        .OrderBy(x=>x.Id)
                        .AsQueryable()
                        .ToPagedList(page, pageSize);
            return View(data);
        }

        public IActionResult Save()
        {
            var data = new LeadCustomerSVM
            {
               LeadCustomer=new Models.LeadCustomer
               {
                   Code=_unitofWork.LeadCustomerRepository.GenerateCode()
               },
               Busines=_unitofWork.BusinesRepository.GetAll(),
               Zones=_unitofWork.ZoneRepository.GetAll()
              
            };
            return View(data);
        }


    }
}
