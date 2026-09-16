using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Ecommerce.Application.Common.Interfaces;
using Ecommerce.Application.Dtos.Orders;
using Ecommerce.Domain.Common;
using Ecommerce.Domain.Entities;
using Ecommerce.Domain.Exceptions;
using Ecommerce.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Ecommerce.Infrastructure.Services
{
    public class OrderService : IOrderService
    {
        private readonly ApplicationDbContext _context;

        public OrderService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<OrderDto> CreateOrderAsync(CreateOrderRequest request, CancellationToken ct = default)
        {
            if (request.Items == null || !request.Items.Any())
            {
                throw new BadRequestException("An order must contain at least one item.");
            }

            // Use an explicit execution strategy and database transaction for consistency
            var strategy = _context.Database.CreateExecutionStrategy();

            return await strategy.ExecuteAsync(async () =>
            {
                await using var transaction = await _context.Database.BeginTransactionAsync(ct);

                try
                {
                    var requestedProductIds = request.Items.Select(i => i.ProductId).Distinct().ToList();

                    // 1. Fetch products from DB
                    var products = await _context.Products
                        .Where(p => requestedProductIds.Contains(p.Id))
                        .ToListAsync(ct);

                    if (products.Count != requestedProductIds.Count)
                    {
                        throw new BadRequestException("One or more products specified in the order do not exist.");
                    }

                    var productDict = products.ToDictionary(p => p.Id);
                    var orderItems = new List<OrderItem>();
                    decimal totalAmount = 0;

                    // 2. Validate stock, deduct inventory, and snapshot item prices
                    foreach (var itemRequest in request.Items)
                    {
                        if (itemRequest.Quantity <= 0)
                        {
                            throw new BadRequestException("Quantity must be greater than zero.");
                        }

                        var product = productDict[itemRequest.ProductId];

                        if (product.StockQuantity < itemRequest.Quantity)
                        {
                            throw new BadRequestException(
                                $"Insufficient stock for '{product.Name}'. Available: {product.StockQuantity}, Requested: {itemRequest.Quantity}");
                        }

                        // Deduct stock
                        product.StockQuantity -= itemRequest.Quantity;

                        // Calculate item cost
                        var lineTotal = product.Price * itemRequest.Quantity;
                        totalAmount += lineTotal;

                        // Create OrderItem snapshot
                        orderItems.Add(new OrderItem
                        {
                            ProductId = product.Id,
                            ProductName = product.Name,
                            UnitPriceAtPurchase = product.Price, // Locked price at time of checkout
                            Quantity = itemRequest.Quantity
                        });
                    }

                    // 3. Create the Order entity
                    var order = new Order
                    {
                        Id = Guid.NewGuid(),
                        UserId = request.UserId,
                        OrderNumber = $"ORD-{DateTime.UtcNow:yyyyMMdd}-{Guid.NewGuid().ToString()[..8].ToUpper()}",
                        ShippingAddress = request.ShippingAddress,
                        Status = OrderStatus.Pending,
                        TotalAmount = totalAmount,
                        Items = orderItems
                    };

                    _context.Orders.Add(order);
                    await _context.SaveChangesAsync(ct);

                    // Commit the transaction
                    await transaction.CommitAsync(ct);

                    return MapToDto(order);
                }
                catch
                {
                    await transaction.RollbackAsync(ct);
                    throw;
                }
            });
        }

        public async Task<OrderDto?> GetOrderByIdAsync(Guid orderId, CancellationToken ct = default)
        {
            var order = await _context.Orders
                .AsNoTracking()
                .Include(o => o.Items)
                .FirstOrDefaultAsync(o => o.Id == orderId, ct);

            return order is null ? null : MapToDto(order);
        }

        public async Task<IReadOnlyList<OrderDto>> GetOrdersByUserIdAsync(Guid userId, CancellationToken ct = default)
        {
            var orders = await _context.Orders
                .AsNoTracking()
                .Include(o => o.Items)
                .Where(o => o.UserId == userId)
                .OrderByDescending(o => o.CreatedAtUTC)
                .ToListAsync(ct);

            return orders.Select(MapToDto).ToList();
        }

        public async Task<OrderDto> UpdateOrderStatusAsync(Guid orderId, OrderStatus newStatus, CancellationToken ct = default)
        {
            var order = await _context.Orders
                .Include(o => o.Items)
                .FirstOrDefaultAsync(o => o.Id == orderId, ct);

            if (order is null)
            {
                throw new NotFoundException("Order", orderId);
            }

            order.Status = newStatus;
            await _context.SaveChangesAsync(ct);

            return MapToDto(order);
        }

        private static OrderDto MapToDto(Order order)
        {
            return new OrderDto
            {
                Id = order.Id,
                UserId = order.UserId,
                OrderNumber = order.OrderNumber,
                TotalAmount = order.TotalAmount,
                Status = order.Status,
                ShippingAddress = order.ShippingAddress,
                CreatedAtUtc = order.CreatedAtUTC,
                Items = order.Items.Select(i => new OrderItemDto
                {
                    Id = i.Id,
                    ProductId = i.ProductId,
                    ProductName = i.ProductName,
                    UnitPriceAtPurchase = i.UnitPriceAtPurchase,
                    Quantity = i.Quantity
                }).ToList()
            };
        }
    }
}
