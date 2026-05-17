namespace StoreZone.Services
{
    public interface IStoresService
    {
        IEnumerable<Product> GetAll();
        Product? GetById(int id);
        Task Create(CreateProductFormViewModel model);
        Task<Product?> Edit(EditStoreFormViewModel model);
        bool Delete(int id);
    }
}
