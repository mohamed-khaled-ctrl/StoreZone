using System.Diagnostics;

namespace StoreZone.Controllers
{
    public class HomeController : Controller
    {
        private readonly IStoresService _storesService;

        public HomeController(IStoresService storesService)
        {
            _storesService = storesService;
        }

        public IActionResult Index()
        {
            var products = _storesService.GetAll();
            return View(products);
        }


        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
