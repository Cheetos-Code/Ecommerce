using Ecommerce.BussinessLogicLayer.DTOS.Category;
using Ecommerce.BussinessLogicLayer.Services;
using ECommerce.DataAccessLayer.Repo;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;

namespace ECommerce.PresentationLayer.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CategoryController : ControllerBase
    {
        private readonly ICategoryService _categoryService;
        public CategoryController(ICategoryService categoryService) 
        {
            _categoryService = categoryService;
        }
        [HttpGet]
        public async Task<ActionResult<GetAllCategoryDto>> GetAll()
        {
            var category=await _categoryService.GetAll();
            return Ok(category);
        }

        [HttpPost]

        public async Task<ActionResult> Add(AddCategoryDto addCategoryDto)
        {
            _categoryService.Add(addCategoryDto);
            return Ok(addCategoryDto);
        }

    }
}
