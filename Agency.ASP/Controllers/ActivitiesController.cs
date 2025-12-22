using Agency.ASP.Services.Activities;
using Agency.ASP.Services.Destination;
using Microsoft.AspNetCore.Mvc;

namespace Agency.ASP.Controllers
{
    public class ActivitiesController : Controller
    {

       
        private readonly ILogger<DestinationController> _logger;
        public IActionResult Index()
        {
            return View();
        }
    }
}
