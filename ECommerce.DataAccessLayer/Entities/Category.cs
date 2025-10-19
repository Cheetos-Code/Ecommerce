using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECommerce.DataAccessLayer.Entities
{
    public class Category
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public int? BrandId { get; set; }
        public ICollection<Brand> brands { get; set; } = new HashSet<Brand>();
    }
}
