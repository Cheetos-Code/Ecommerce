using ECommerce.DataAccessLayer.Context;
using ECommerce.DataAccessLayer.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.SqlServer.Query.Internal;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECommerce.DataAccessLayer.Repo
{
    public class BrandRepo: IbrandRepo
    {
        private readonly ApplicationDbContext _context;

        public BrandRepo(ApplicationDbContext context)
        {
            _context = context;
        }
        public async Task<IEnumerable<Brand>>GetAll()=> await _context.Brands.ToListAsync();
        public async Task Add(Brand brand)
        {
            await _context.Brands.AddAsync(brand);
            await _context.SaveChangesAsync();
        }
        
    }
}
