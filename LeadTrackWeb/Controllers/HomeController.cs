using System.Diagnostics;
using LeadTrackWeb.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using LeadTrackWeb.ViewModel;
using System.Reflection.Metadata;
using LeadTrackWeb.Repository;
using LeadTrackWeb.Enum;

namespace LeadTrackWeb.Controllers
{
    [Authorize]
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private protected IUnitofWork _unitofWork;
        public HomeController(ILogger<HomeController> logger , IUnitofWork unitofWork)
        {
            _unitofWork= unitofWork;
            _logger = logger;
        }

        public IActionResult Index()
        {
            var today = DateTime.Today;

            var latestFollowUps = _unitofWork.CustomerFollowUpRepository.GetAll()
                            .GroupBy(x => x.CustomerId)
                            .Select(g => g.OrderByDescending(x => x.Id).FirstOrDefault());
            var data = new DashboardVM
            {
                TotalLeads = _unitofWork.LeadCustomerRepository.GetAll().Count(),

                ToDayDiscussion=_unitofWork.CustomerFollowUpRepository.GetAll()
                                .Count(x=>x.DiscussionDate.HasValue && x.DiscussionDate.Value.Date== today),

                NewLeads=_unitofWork.LeadCustomerRepository.GetAll()
                          .Count(x=>x.CreatedDate.HasValue && x.CreatedDate.Value.Date== today),

                ReminderLeads = latestFollowUps
                                .Count(x => x.NextFollowUpDate.Date == today && x.LeadStatus != LeadCustomerStatus.New)


            };
            return View(data);
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
