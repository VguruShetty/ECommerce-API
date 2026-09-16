using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ecommerce.Application.Dtos.Orders
{
    public record CreateOrderItemRequest(
        Guid ProductId,
        int Quantity
    );

    public record CreateOrderRequest(
        Guid UserId,
        string ShippingAddress,
        List<CreateOrderItemRequest> Items
    );
}
