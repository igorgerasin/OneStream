using OneStream.Data;
using SharedLibrary;

namespace OneStreamAdmin.Services
{
    public class Repository : IRepository
    {

        private readonly ISqlDataAccess _sqlData;
        public Repository(ISqlDataAccess sqlData)
        {
            _sqlData = sqlData;
        }

        public async Task<IEnumerable<Category>> GetCategories()
        {
            var categs = await _sqlData.LoadData<Category,
                dynamic>("dbo.RimanCategs_GetAll", new { });
            return categs;
        }

        public async Task<int> CategoryAdd(string entity)
        {
            int result = await _sqlData.SaveData("dbo.RimanCategs_Add", new{CategName = entity});
            return result;
        }

        public async Task<int> CategoryUpdate(Category entity)
        {
            int result = await _sqlData.SaveData("dbo.RimanCategs_Update", entity);
            return result;
        }

        public async Task<int> CategoryDelete(int id)
        {
            int result = await _sqlData.SaveData("dbo.RimanCategs_Delete", new { Id = id });
            return result;
        }


    }

}
