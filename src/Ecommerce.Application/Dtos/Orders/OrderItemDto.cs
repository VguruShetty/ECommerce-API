using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ecommerce.Application.Dtos.Orders
{
    public class OrderItemDto
    {
        public Guid Id { get; set; }
        public Guid ProductId { get; set; }
        public string ProductName { get; set; } = string.Empty;
        public decimal UnitPriceAtPurchase { get; set; }
        public int Quantity { get; set; }
        public decimal TotalPrice => UnitPriceAtPurchase * Quantity;
    }
}
