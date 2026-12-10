using LaptopStore.Api.DTOs.Common;
using LaptopStore.Api.DTOs.Orders;
using LaptopStore.Api.Helpers;
using LaptopStore.Api.Models;
using LaptopStore.Api.Repositories.Interfaces;
using LaptopStore.Api.Services.Interfaces;

namespace LaptopStore.Api.Services.Implementations;

public class OrderService : IOrderService
{
    private readonly IOrderRepository _orderRepository;
    private readonly ICartRepository _cartRepository;
    private readonly IProductRepository _productRepository;
    private readonly IUserService _userService;

    public OrderService(
        IOrderRepository orderRepository,
        ICartRepository cartRepository,
        IProductRepository productRepository,
        IUserService userService)
    {
        _orderRepository = orderRepository;
        _cartRepository = cartRepository;
        _productRepository = productRepository;
        _userService = userService;
    }

    /// <summary>
    /// Đặt hàng COD từ giỏ hàng hiện tại.
    /// Sử dụng Database Transaction đảm bảo tính nguyên tử (Atomicity): kiểm tra tồn kho, trừ kho, tạo đơn và xóa giỏ hàng.
    /// </summary>
    public async Task<OrderDto> CreateOrderFromCartAsync(int userId, CreateOrderDto dto)
    {
        await _userService.EnsureActiveUserAsync(userId);

        await using var transaction = await _orderRepository.BeginTransactionAsync();

        var cart = await _cartRepository.GetCartByUserIdAsync(userId, createIfMissing: false);
        if (cart == null || cart.Items.Count == 0)
        {
            throw new AppException("Giỏ hàng đang trống, không thể tiến hành đặt hàng.", 400);
        }

        var orderItems = new List<OrderItem>();
        decimal totalAmount = 0m;

        foreach (var cartItem in cart.Items)
        {
            // Truy vấn lại sản phẩm mới nhất trong phạm vi Transaction để chống lệch tồn kho
            var product = await _productRepository.GetByIdAsync(cartItem.ProductId, includeInactive: true);
            if (product == null || !product.IsActive)
            {
                throw new AppException(
                    $"Sản phẩm '{cartItem.Product?.Name ?? ("#" + cartItem.ProductId)}' đã ngừng kinh doanh. Vui lòng xóa khỏi giỏ hàng.",
                    400);
            }

            if (product.Stock < cartItem.Quantity)
            {
                throw new AppException(
                    $"Sản phẩm '{product.Name}' chỉ còn {product.Stock} máy trong kho, không đủ số lượng ({cartItem.Quantity}) bạn đặt.",
                    400);
            }

            // Trừ tồn kho
            product.Stock -= cartItem.Quantity;
            product.UpdatedAt = DateTime.UtcNow;
            _productRepository.Update(product);

            var lineTotal = product.Price * cartItem.Quantity;
            totalAmount += lineTotal;

            orderItems.Add(new OrderItem
            {
                ProductId = product.Id,
                ProductName = product.Name,
                UnitPrice = product.Price,
                Quantity = cartItem.Quantity,
                LineTotal = lineTotal
            });
        }

        var orderCode = $"ORD-{DateTime.UtcNow:yyyyMMdd}-{Guid.NewGuid().ToString("N")[..6].ToUpperInvariant()}";

        var order = new Order
        {
            OrderCode = orderCode,
            UserId = userId,
            ReceiverName = dto.ReceiverName.Trim(),
            ReceiverPhone = dto.ReceiverPhone.Trim(),
            ShippingAddress = dto.ShippingAddress.Trim(),
            Note = string.IsNullOrWhiteSpace(dto.Note) ? null : dto.Note.Trim(),
            PaymentMethod = "COD",
            TotalAmount = totalAmount,
            Status = OrderStatusConstants.Pending,
            CreatedAt = DateTime.UtcNow,
            Items = orderItems
        };

        await _orderRepository.AddAsync(order);

        // Làm trống giỏ hàng sau khi tạo đơn
        _cartRepository.ClearCartItems(cart.Items);
        cart.UpdatedAt = DateTime.UtcNow;

        await _orderRepository.SaveChangesAsync();
        await transaction.CommitAsync();

        var createdOrder = await _orderRepository.GetByIdWithDetailsAsync(order.Id);
        return MapOrderToDto(createdOrder!);
    }

    public async Task<PagedResult<OrderDto>> GetMyOrdersAsync(int userId, string? status, int page, int pageSize)
    {
        await _userService.EnsureActiveUserAsync(userId);
        ValidatePagingAndStatus(status, page, pageSize);

        var (items, totalCount) = await _orderRepository.GetPagedOrdersAsync(userId, status, null, page, pageSize);

        return new PagedResult<OrderDto>
        {
            Items = items.Select(MapOrderToDto),
            Page = page,
            PageSize = pageSize,
            TotalItems = totalCount
        };
    }

    public async Task<OrderDto> GetOrderByIdAsync(int requesterId, string requesterRole, int orderId)
    {
        if (requesterRole != RoleConstants.Admin)
        {
            await _userService.EnsureActiveUserAsync(requesterId);
        }

        var order = await _orderRepository.GetByIdWithDetailsAsync(orderId)
            ?? throw new AppException($"Không tìm thấy đơn hàng #{orderId}.", 404);

        // Ngăn lỗ hổng IDOR: User thường không được xem chi tiết đơn của User khác
        if (requesterRole != RoleConstants.Admin && order.UserId != requesterId)
        {
            throw new AppException("Bạn không có quyền xem đơn hàng của người dùng khác.", 403);
        }

        return MapOrderToDto(order);
    }

    /// <summary>
    /// Khách hàng hủy đơn hàng của chính mình (chỉ hợp lệ khi đơn còn ở trạng thái Pending - Chờ xác nhận).
    /// Tự động hoàn lại số lượng tồn kho trong Transaction.
    /// </summary>
    public async Task<OrderDto> CancelMyOrderAsync(int userId, int orderId, string? cancelReason)
    {
        await _userService.EnsureActiveUserAsync(userId);

        await using var transaction = await _orderRepository.BeginTransactionAsync();

        var order = await _orderRepository.GetByIdWithDetailsAsync(orderId)
            ?? throw new AppException($"Không tìm thấy đơn hàng #{orderId}.", 404);

        if (order.UserId != userId)
        {
            throw new AppException("Bạn không có quyền hủy đơn hàng của người dùng khác.", 403);
        }

        if (order.Status != OrderStatusConstants.Pending)
        {
            throw new AppException(
                $"Không thể hủy đơn hàng vì đơn đang ở trạng thái '{OrderStatusConstants.ToVietnamese(order.Status)}'. Chỉ hủy được khi còn 'Chờ xác nhận'.",
                400);
        }

        // Hoàn lại tồn kho cho từng sản phẩm
        foreach (var item in order.Items)
        {
            var product = await _productRepository.GetByIdAsync(item.ProductId, includeInactive: true);
            if (product != null)
            {
                product.Stock += item.Quantity;
                product.UpdatedAt = DateTime.UtcNow;
                _productRepository.Update(product);
            }
        }

        order.Status = OrderStatusConstants.Cancelled;
        order.CancelReason = string.IsNullOrWhiteSpace(cancelReason)
            ? "Khách hàng yêu cầu hủy đơn"
            : cancelReason.Trim();
        order.UpdatedAt = DateTime.UtcNow;

        await _orderRepository.SaveChangesAsync();
        await transaction.CommitAsync();

        return MapOrderToDto(order);
    }

    public async Task<PagedResult<OrderDto>> GetAllOrdersForAdminAsync(
        string? status, string? keyword, int page, int pageSize)
    {
        ValidatePagingAndStatus(status, page, pageSize);

        var (items, totalCount) = await _orderRepository.GetPagedOrdersAsync(null, status, keyword, page, pageSize);

        return new PagedResult<OrderDto>
        {
            Items = items.Select(MapOrderToDto),
            Page = page,
            PageSize = pageSize,
            TotalItems = totalCount
        };
    }

    /// <summary>
    /// Admin cập nhật trạng thái đơn hàng theo đúng máy trạng thái:
    /// Pending -> Shipping / Cancelled
    /// Shipping -> Completed / Cancelled
    /// Completed / Cancelled -> Không được chuyển tiếp.
    /// </summary>
    public async Task<OrderDto> UpdateOrderStatusByAdminAsync(int orderId, UpdateOrderStatusDto dto)
    {
        var newStatus = dto.Status.Trim();
        if (!OrderStatusConstants.AllStatuses.Contains(newStatus))
        {
            throw new AppException(
                $"Trạng thái '{newStatus}' không hợp lệ. Chỉ chấp nhận: Pending, Shipping, Completed, Cancelled.",
                400);
        }

        await using var transaction = await _orderRepository.BeginTransactionAsync();

        var order = await _orderRepository.GetByIdWithDetailsAsync(orderId)
            ?? throw new AppException($"Không tìm thấy đơn hàng #{orderId}.", 404);

        var currentStatus = order.Status;
        if (currentStatus == newStatus)
        {
            throw new AppException($"Đơn hàng hiện đã ở trạng thái '{OrderStatusConstants.ToVietnamese(currentStatus)}'.", 400);
        }

        var isValidTransition = (currentStatus, newStatus) switch
        {
            (OrderStatusConstants.Pending, OrderStatusConstants.Shipping) => true,
            (OrderStatusConstants.Pending, OrderStatusConstants.Cancelled) => true,
            (OrderStatusConstants.Shipping, OrderStatusConstants.Completed) => true,
            (OrderStatusConstants.Shipping, OrderStatusConstants.Cancelled) => true,
            _ => false
        };

        if (!isValidTransition)
        {
            throw new AppException(
                $"Chuyển trạng thái không hợp lệ: Không thể chuyển từ '{OrderStatusConstants.ToVietnamese(currentStatus)}' sang '{OrderStatusConstants.ToVietnamese(newStatus)}'.",
                400);
        }

        // Nếu Admin hủy đơn (từ Pending hoặc Shipping), hoàn lại tồn kho
        if (newStatus == OrderStatusConstants.Cancelled)
        {
            foreach (var item in order.Items)
            {
                var product = await _productRepository.GetByIdAsync(item.ProductId, includeInactive: true);
                if (product != null)
                {
                    product.Stock += item.Quantity;
                    product.UpdatedAt = DateTime.UtcNow;
                    _productRepository.Update(product);
                }
            }

            order.CancelReason = string.IsNullOrWhiteSpace(dto.CancelReason)
                ? "Quản trị viên hủy đơn hàng"
                : dto.CancelReason.Trim();
        }

        order.Status = newStatus;
        order.UpdatedAt = DateTime.UtcNow;

        await _orderRepository.SaveChangesAsync();
        await transaction.CommitAsync();

        return MapOrderToDto(order);
    }

    private static void ValidatePagingAndStatus(string? status, int page, int pageSize)
    {
        if (page < 1 || pageSize < 1 || pageSize > 50)
        {
            throw new AppException("Tham số phân trang không hợp lệ (page >= 1, 1 <= pageSize <= 50).", 400);
        }

        if (!string.IsNullOrWhiteSpace(status) && !OrderStatusConstants.AllStatuses.Contains(status.Trim()))
        {
            throw new AppException(
                $"Bộ lọc trạng thái '{status}' không hợp lệ. Chỉ chấp nhận: Pending, Shipping, Completed, Cancelled.",
                400);
        }
    }

    private static OrderDto MapOrderToDto(Order o) => new()
    {
        Id = o.Id,
        OrderCode = o.OrderCode,
        UserId = o.UserId,
        UserEmail = o.User?.Email ?? string.Empty,
        ReceiverName = o.ReceiverName,
        ReceiverPhone = o.ReceiverPhone,
        ShippingAddress = o.ShippingAddress,
        Note = o.Note,
        PaymentMethod = o.PaymentMethod,
        TotalAmount = o.TotalAmount,
        Status = o.Status,
        StatusText = OrderStatusConstants.ToVietnamese(o.Status),
        CancelReason = o.CancelReason,
        CreatedAt = o.CreatedAt,
        UpdatedAt = o.UpdatedAt,
        Items = o.Items.Select(i => new OrderItemDto
        {
            ProductId = i.ProductId,
            ProductName = i.ProductName,
            UnitPrice = i.UnitPrice,
            Quantity = i.Quantity,
            LineTotal = i.LineTotal
        }).ToList()
    };
}
