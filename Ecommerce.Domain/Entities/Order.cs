using Ecommerce.Domain.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ecommerce.Domain.Entities
{
    public class Order : BaseEntity
    {
        public DateTime OrderData { get; set; } = DateTime.Now;
        public decimal TotalAmount { get; set; }

        //Identity User Id
        public string UserId { get; set; } = string.Empty;
        public ICollection<OrderItem> OrderItems { get; set; } = new List<OrderItem>();
    }
}