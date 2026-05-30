using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using OneStreamServer.Data;
using SharedLibrary;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace OneStreamServer.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SaleController : ControllerBase
    {
        private readonly ApplicationDbContext _dbContext;

        public SaleController(ApplicationDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        [HttpGet("GetList")]
        public async Task<IActionResult> GetList()
        {

            var responseApi = new ResponseAPI<List<Product>>();
            var listProducts = new List<Product>();

            try
            {
                foreach (var item in await _dbContext.RimanProducts.ToListAsync())
                {
                    listProducts.Add(new Product
                    {
                        Id = item.Id,
                        ProdName = item.ProdName,
                        ImageUrl = item.ImageUrl,
                    });
                }

                responseApi.IsSuccess = true;
                responseApi.Value = listProducts;
            }
            catch (Exception ex)
            {
                responseApi.IsSuccess = false;
                responseApi.Message = ex.Message;

            }
            return Ok(responseApi);

        }

        [HttpGet("{prodId:int}")]
        public async Task<ActionResult<ResponseAPI<Product>>> GetProduct(int prodId)
        {

            var response = new ResponseAPI<Product>();
            Product product = null;

            product = await _dbContext.RimanProducts
                    .FirstOrDefaultAsync(p => p.Id == prodId);

            if (product == null)
            {
                response.IsSuccess = false;
                response.Message = "Sorry, but this product does not exist.";
            }
            else
            {
                response.IsSuccess = true;
                response.Value = product;
            }

            return response;
        }
    }
}
