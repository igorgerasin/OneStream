using SharedLibrary;

namespace OneStreamAdmin.Services
{
    public interface IRepository
    {
        Task<IEnumerable<Category>> GetCategories();
        Task<int> CategoryAdd(string entity);
        Task<int> CategoryUpdate(Category entity);
        Task<int> CategoryDelete(int id);

    }
}
