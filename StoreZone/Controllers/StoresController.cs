namespace StoreZone.Controllers
{
    public class StoresController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly ICategoriesService _categoriesService;
        private readonly IStoresService _storesService;
        public StoresController(ApplicationDbContext context, ICategoriesService categoriesService, IStoresService storesService)
        {
            _context = context;
            _categoriesService = categoriesService;
            _storesService = storesService;
        }
        public IActionResult Index()
        {
            var products = _storesService.GetAll();
            return View(products);
        } 

        public IActionResult Details(int id)
        {
            var product = _storesService.GetById(id);
            if(product is null)
            {
                return NotFound();
            }
            return View(product);
        }

        [HttpGet]
        public IActionResult Create()
        {

            CreateProductFormViewModel model = new()
            {
                Categories = _categoriesService.GetSelectList()
            };
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CreateProductFormViewModel model)
        {
            if (!ModelState.IsValid)
            {
                model.Categories = _categoriesService.GetSelectList();
                return View(model);
            }
            await _storesService.Create(model);
            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public IActionResult Edit(int id)
        {
            var product = _storesService.GetById(id);

            if (product is null)
                return NotFound();

            EditStoreFormViewModel model = new()
            {
                Id = product.Id,
                Name = product.Name,
                Description = product.Description,
                Price = product.Price,
                CategoryId = product.CategoryId,
                CurrentImage = product.ImageUrl,
                Categories = _categoriesService.GetSelectList()
            };

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(EditStoreFormViewModel model)
        {
            if (!ModelState.IsValid)
            {
                model.Categories = _categoriesService.GetSelectList();

                return View(model);
            }

            var product = await _storesService.Edit(model);

            if (product is null)
                return BadRequest();

            return RedirectToAction(nameof(Index));
        }

        [HttpDelete]
        public IActionResult Delete(int id)
        {
            var isDeleted = _storesService.Delete(id);

            return isDeleted ? Ok() : BadRequest();
        }
    }
}
