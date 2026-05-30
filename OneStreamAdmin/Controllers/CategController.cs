using Microsoft.AspNetCore.Mvc;
using OneStreamAdmin.Services;
using SharedLibrary;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace OneStreamAdmin.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CategController : ControllerBase
    {
        private readonly ILogger<CategController> _logger;
        private readonly IRepository _repository;

        public CategController(ILogger<CategController> logger, IRepository repository)
        {
            _logger = logger;
            _repository = repository;
        }

        [HttpGet]
        [Route("GetAllCategories")]
        public async Task<IEnumerable<Category>> GetAllCategories()
        {
            return await _repository.GetCategories();
        }


        // GET api/<CategController>/5
        [HttpGet("{id}")]
        public string Get(int id)
        {
            return "value";
        }

        // POST api/<CategController>
        [HttpPost]
        [Route("AddCategory")]
        public async Task<string> AddCategory([FromBody] Category category)
        {
            int result = await _repository.CategoryAdd(category.CategName);
            return result.ToString();
        }

        // PUT api/<CategController>/5
        [HttpPut("{id}")]
        [Route("UpdateCategory")]
        public async Task<string> UpdateCategory([FromBody] Category category)   
        {
            int result = await _repository.CategoryUpdate(category);
            return result.ToString();
        }

        // DELETE api/<CategController>/5
        [HttpDelete("{id}")]
        public async Task<string> DeleteCategory(int id)
        {
            int result = await _repository.CategoryDelete(id);
            return result.ToString()    ;
        }
    }
}
