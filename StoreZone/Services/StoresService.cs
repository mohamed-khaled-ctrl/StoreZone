namespace StoreZone.Services
{
    public class StoresService : IStoresService
    {
        private readonly ApplicationDbContext _context;
        private readonly IWebHostEnvironment _environment;
        private readonly string _imagesPath;
        public StoresService(ApplicationDbContext context, IWebHostEnvironment environment)
        {
            _context = context;
            _environment = environment;
            _imagesPath = Path.Combine(environment.WebRootPath,FileSettings.ImagesPath.TrimStart('/'));
        }
        public IEnumerable<Product> GetAll()
        {
            return _context.Products
                .Include(P => P.Category)
                .AsNoTracking()
                .ToList();
        }
        public Product? GetById(int id)
        {

            return _context.Products
                .Include(P => P.Category)
                .AsNoTracking()
                .SingleOrDefault(P => P.Id == id);
        }
        public async Task Create(CreateProductFormViewModel model)
        {
            var imageName = await SaveImage(model.Image!);

            Product product = new()
            {
                Name = model.Name,
                Description = model.Description,
                Price = model.Price,
                CategoryId = model.CategoryId,
                ImageUrl = $"/assets/images/stores/{imageName}"
            };

            _context.Products.Add(product);

            await _context.SaveChangesAsync();
        }

        public async Task<Product?> Edit(EditStoreFormViewModel model)
        {
            var product = _context.Products.Find(model.Id);

            if (product is null)
                return null;

            // Check if user uploaded new image
            var hasNewImage = model.Image is not null;

            // Save old image path
            var oldImage = product.ImageUrl;

            // Update product data
            product.Name = model.Name;
            product.Description = model.Description;
            product.Price = model.Price;
            product.CategoryId = model.CategoryId;

            // Save new image if exists
            if (hasNewImage)
            {
                var imageName = await SaveImage(model.Image!);

                product.ImageUrl = $"/assets/images/stores/{imageName}";
            }

            // Save changes
            var affectedRows = await _context.SaveChangesAsync();

            if (affectedRows > 0)
            {
                // Delete old image after successful update
                if (hasNewImage)
                {
                    var oldImageName = Path.GetFileName(oldImage);

                    var oldImagePath = Path.Combine(_imagesPath, oldImageName);

                    File.Delete(oldImagePath);
                }

                return product;
            }
            else
            {
                // Delete newly uploaded image if save failed
                if (hasNewImage)
                {
                    var newImageName = Path.GetFileName(product.ImageUrl);

                    var newImagePath = Path.Combine(_imagesPath, newImageName);

                    File.Delete(newImagePath);
                }

                return null;
            }
        }

        public bool Delete(int id)
        {
            var isDeleted = false;

            var product = _context.Products.Find(id);

            if (product is null)
                return isDeleted;

            _context.Products.Remove(product);

            var effectedRows = _context.SaveChanges();

            if (effectedRows > 0)
            {
                isDeleted = true;

                // Delete image from server
                var imageName = Path.GetFileName(product.ImageUrl);

                var imagePath = Path.Combine(_imagesPath, imageName);

                if (File.Exists(imagePath))
                {
                    File.Delete(imagePath);
                }
            }

            return isDeleted;
        }

        private async Task<string> SaveImage(IFormFile image)
        {
            var imageName = $"{Guid.NewGuid()}{Path.GetExtension(image.FileName)}";

            var path = Path.Combine(_imagesPath, imageName);

            using var stream = File.Create(path);

            await image.CopyToAsync(stream);

            return imageName;
        }

        
    }
}
