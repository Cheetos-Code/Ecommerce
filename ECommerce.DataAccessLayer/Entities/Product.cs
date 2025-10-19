using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECommerce.DataAccessLayer.Entities
{
    public class Product
    {
        public int Id { get; set; }
        public double Price { get; set; }
        public string Name { get; set; }
        public int Quantity { get; set; }
        public int? BrandId { get; set; }
        public int? CategoryId { get; set; }
        public Brand Brand { get; set; }
        public Category Category { get; set; }
    }
}
