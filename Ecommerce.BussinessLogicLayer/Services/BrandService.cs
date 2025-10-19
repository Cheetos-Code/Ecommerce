using Ecommerce.BussinessLogicLayer.DTOS.Brand;
using ECommerce.DataAccessLayer.Entities;
using ECommerce.DataAccessLayer.Repo;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ecommerce.BussinessLogicLayer.Services
{
    public class BrandService:IBrandService
    {

        private readonly IbrandRepo _brandRepo;
        public BrandService(IbrandRepo brandRepo)
        {
            _brandRepo = brandRepo;
        }

        public async Task<IEnumerable<GetBrandDto>> GetAll() 
        {

           var BrandDb = await _brandRepo.GetAll();
            var BrandDto = BrandDb.Select(brand => new GetBrandDto()
            {
                Id = brand.Id,
                Name = brand.Name,


            });
            return BrandDto;
           
        }
        public async Task Add(AddBrandDto brandDto)
        {
            Brand brandDb = new Brand()
            { 
            Name= brandDto.Name
            };
           await _brandRepo.Add(brandDb);
        }
    }
}
