namespace ProductCatalog.DAL.IRepositories
{
    public interface IProductCategoryRepository
    {
        void AddMapping(int productId, int categoryId);
        void DeleteByProduct(int productId);
    }
}
