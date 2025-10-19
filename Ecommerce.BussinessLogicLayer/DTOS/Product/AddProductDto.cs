using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ecommerce.BussinessLogicLayer.DTOS.Product
{
    public class AddProductDto
    {
        public string Name { get; set; }
       public double Price { get; set; }
        public  int Quantity { get; set; }
    }
}
