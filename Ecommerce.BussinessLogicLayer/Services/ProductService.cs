using Ecommerce.BussinessLogicLayer.DTOS.Product;
using ECommerce.DataAccessLayer.Context;
using ECommerce.DataAccessLayer.Entities;
using ECommerce.DataAccessLayer.Repo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ecommerce.BussinessLogicLayer.Services
{
    public class ProductService: IProductService
    {
        
        private readonly IProductRepo  _ProductRepo;
        public ProductService(IProductRepo ProductRepo)
        {
            _ProductRepo = ProductRepo;
        }
        public async Task<IEnumerable<GetAllProductDto>> GetAll()
        {
            var ProductDb =await _ProductRepo.GetAll();
            var ProductDTO = ProductDb.Select(product => new GetAllProductDto()
            {

                ID = product.Id,
                Name = product.Name,
                Price = product.Price
            });
            return ProductDTO;
        }
        public async Task Add(AddProductDto productDto)
        {
            var productDb=new Product() { 
            Name = productDto.Name,
            Price = productDto.Price,
            Quantity=productDto.Quantity
            };
            await _ProductRepo.Add(productDb);
        }
       
    }
}
