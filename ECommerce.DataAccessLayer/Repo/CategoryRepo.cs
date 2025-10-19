using ECommerce.DataAccessLayer.Context;
using ECommerce.DataAccessLayer.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECommerce.DataAccessLayer.Repo
{
    public class CategoryRepo: ICategoryRepo
    {
        private readonly ApplicationDbContext _context;
        public CategoryRepo(ApplicationDbContext context)
        {
           _context = context;
        }

        public async Task<IEnumerable<Category>> GetAll() => await _context.Categories.ToListAsync();

        public async Task add(Category category)
        {
            await _context.Categories.AddAsync(category);
            await _context.SaveChangesAsync();
        }
        
        
    }
}
