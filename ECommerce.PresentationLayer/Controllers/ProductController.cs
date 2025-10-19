using Ecommerce.BussinessLogicLayer.DTOS.Product;
using Ecommerce.BussinessLogicLayer.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace ECommerce.PresentationLayer.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductController : ControllerBase

    {
        private readonly IProductService _productService;
        public ProductController(IProductService productService)
        {
            _productService = productService;
        }
        [HttpGet]
        public async Task<ActionResult<GetAllProductDto>> GetAll()
        {
            var product = await _productService.GetAll();
            return Ok(product);


        }
        [HttpPost]
        public async Task<ActionResult> AddAll(AddProductDto productDto)
        {
            await _productService.Add(productDto);
            return Ok(productDto);
        }
    }
}