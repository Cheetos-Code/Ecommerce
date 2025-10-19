using ECommerce.DataAccessLayer.Context;
using ECommerce.DataAccessLayer.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECommerce.DataAccessLayer.Repo
{public class ProductRepo:IProductRepo
    {
        private readonly ApplicationDbContext _context;

        public ProductRepo(ApplicationDbContext context)
        {
            _context = context;
        }
        public async Task<IEnumerable<Product>> GetAll() => await _context.products.ToListAsync();
        public async Task Add(Product product)
        {
            await _context.products.AddAsync(product);
            await _context.SaveChangesAsync();
        }
        
    }
}
