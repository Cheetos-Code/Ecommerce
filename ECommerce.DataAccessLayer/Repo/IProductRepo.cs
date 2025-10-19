using ECommerce.DataAccessLayer.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECommerce.DataAccessLayer.Repo
{
    public interface IProductRepo
    {
        Task<IEnumerable<Product>> GetAll();
        Task Add(Product product);
    }
}
