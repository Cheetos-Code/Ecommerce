using Ecommerce.BussinessLogicLayer.DTOS.Product;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ecommerce.BussinessLogicLayer.Services
{
    public interface IProductService
    {
     
        public Task<IEnumerable<GetAllProductDto>> GetAll();
        public Task Add(AddProductDto productDto);



    }
}
