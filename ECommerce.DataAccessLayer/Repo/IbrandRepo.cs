using ECommerce.DataAccessLayer.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECommerce.DataAccessLayer.Repo
{
    public interface IbrandRepo
    {
        public  Task<IEnumerable<Brand>> GetAll();
        public Task Add(Brand brand);

    }
}
