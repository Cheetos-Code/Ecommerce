using Ecommerce.BussinessLogicLayer.DTOS.Category;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ecommerce.BussinessLogicLayer.Services
{
    public interface ICategoryService
    {
        public Task<IEnumerable<GetAllCategoryDto>> GetAll();
        public Task Add(AddCategoryDto Category);

    }
}
