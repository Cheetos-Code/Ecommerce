using Ecommerce.BussinessLogicLayer.DTOS.Brand;
using Ecommerce.BussinessLogicLayer.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Runtime.InteropServices;

namespace ECommerce.PresentationLayer.Controllers
{
    [Route("api/[controller]")]
    [ApiController]


    public class BrandController : ControllerBase
    {
        private readonly IBrandService _brandService;
        public BrandController(IBrandService brandService) {

            _brandService = brandService;
        }

        [HttpGet]
        public async Task<ActionResult<GetBrandDto>> GettAll()
        {
           var Brand = await _brandService.GetAll();
            return Ok(Brand);
        }
        [HttpPost]
        public async Task<ActionResult> Add(AddBrandDto brandDto)
        {
            await _brandService.Add(brandDto);
            return Ok();
        }
    }
}
