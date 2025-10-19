using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ecommerce.BussinessLogicLayer.DTOS.Product
{
    public class GetAllProductDto
    {
        public int ID { get; set; }
        public string Name { get; set; }
        public double Price { get; set; }

    }
}
