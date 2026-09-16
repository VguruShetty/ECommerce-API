using Ecommerce.Application.Common.Interfaces;
using Ecommerce.Application.Dtos.Orders;
using Ecommerce.Domain.Common;
using Ecommerce.Domain.Exceptions;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Ecommerce.Api.Controllers
{
    [ApiController]
    [Route("api/v1/[controller]")]
    public class OrdersController : ControllerBase
    {
        private readonly IOrderService _orderService;

        public OrdersController(IOrderService orderService)
        {
            _orderService = orderService;
        }

        [HttpPost]
        [ProducesResponseType(typeof(OrderDto), StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> CreateOrder([FromBody] CreateOrderRequest request, CancellationToken ct)
        {
            var order = await _orderService.CreateOrderAsync(request, ct);
            return CreatedAtAction(nameof(GetById), new { id = order.Id }, order);
        }

        [HttpGet("{id:guid}")]
        [ProducesResponseType(typeof(OrderDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetById(Guid id, CancellationToken ct)
        {
            var order = await _orderService.GetOrderByIdAsync(id, ct);
            if (order is null)
            {
                throw new NotFoundException("Order", id);
            }

            return Ok(order);
        }

        [HttpGet("user/{userId:guid}")]
        [ProducesResponseType(typeof(IReadOnlyList<OrderDto>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetByUserId(Guid userId, CancellationToken ct)
        {
            var orders = await _orderService.GetOrdersByUserIdAsync(userId, ct);
            return Ok(orders);
        }

        [HttpPatch("{id:guid}/status")]
        [ProducesResponseType(typeof(OrderDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> UpdateStatus(Guid id, [FromBody] OrderStatus newStatus, CancellationToken ct)
        {
            var updatedOrder = await _orderService.UpdateOrderStatusAsync(id, newStatus, ct);
            return Ok(updatedOrder);
        }
    }
}
