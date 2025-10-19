using ECommerce.DataAccessLayer.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECommerce.DataAccessLayer.Repo
{
    public interface ICategoryRepo
    {
        public Task<IEnumerable<Category>> GetAll();
        public Task add(Category category);
    }
}
