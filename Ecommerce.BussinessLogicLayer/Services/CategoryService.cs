using Ecommerce.BussinessLogicLayer.DTOS.Category;
using ECommerce.DataAccessLayer.Entities;
using ECommerce.DataAccessLayer.Repo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ecommerce.BussinessLogicLayer.Services
{
    public class CategoryService:ICategoryService
    {
        private readonly ICategoryRepo _CategoryRepo;
        public CategoryService(ICategoryRepo categoryRepo) 
        { 
            _CategoryRepo = categoryRepo;
        }

        public async Task<IEnumerable<GetAllCategoryDto>> GetAll()
        {
          var CategoryDb=await _CategoryRepo.GetAll();
            var CategoryDto = CategoryDb.Select(category => new GetAllCategoryDto() { Id=category.Id,Name=category.Name});
            return CategoryDto;
        }
        public async Task Add(AddCategoryDto Category)
        {
            var categoryDb = new Category()
            {
                Name = Category.Name,
            };
            await _CategoryRepo.add(categoryDb);
        }
    }
}
