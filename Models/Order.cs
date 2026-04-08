using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ICOMMES.Models
{
    public class Order
    {
        public int Id { get; set; }
        public int ProductId { get; set; }
        public int  UserId { get; set; }

        public int  TotalCount { get; set; }

        public double TotalPrice { get; set; }

        public DATEOrderDate { get; set; }

        public string  OrderStatus{ get; set; }

    }
}
