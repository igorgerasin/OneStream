
using SharedLibrary;

namespace OneStreamClient.Services
{
    public interface IProductService
    {
        Task<List<Product>> List();
        Task<Product> GetProduct(int productId);
        Task<List<Category>> GetCategories();
        Task<string> AddCategory(Category category);
        Task<string> UpdateCategory(Category category);
        Task<string> DeleteCategory(int categoryId);
    }
}
