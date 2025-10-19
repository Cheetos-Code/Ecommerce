using Ecommerce.BussinessLogicLayer.DTOS.Brand;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ecommerce.BussinessLogicLayer.Services
{
    public interface IBrandService
    {
      public  Task<IEnumerable<GetBrandDto>> GetAll();
       public Task Add(AddBrandDto brandDto);


    }
}
