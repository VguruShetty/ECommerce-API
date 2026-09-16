using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Ecommerce.Application.Dtos.Orders;
using Ecommerce.Domain.Common;

namespace Ecommerce.Application.Common.Interfaces
{
    public interface IOrderService
    {
        Task<OrderDto> CreateOrderAsync(CreateOrderRequest request, CancellationToken ct = default);
        Task<OrderDto?> GetOrderByIdAsync(Guid orderId, CancellationToken ct = default);
        Task<IReadOnlyList<OrderDto>> GetOrdersByUserIdAsync(Guid userId, CancellationToken ct = default);
        Task<OrderDto> UpdateOrderStatusAsync(Guid orderId, OrderStatus newStatus, CancellationToken ct = default);
    }
}
