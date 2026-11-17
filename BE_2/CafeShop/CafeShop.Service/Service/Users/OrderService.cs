using AutoMapper;
using CafeShop.Data.Repository.UnitOfWork;
using CafeShop.DTO.Order.Requests;
using CafeShop.DTO.Order.Responses;
using CafeShop.DTO.Notifications;
using CafeShop.Model;
using CafeShop.Repositories.IRepository;
using CafeShop.Service.Helpers;
using CafeShop.Service.IService;
using CafeShop.Service.IService.Users;
using CafeShop.Service.IService.Notifications;
using CafeShop.Services.IServices;
using CafeShop.Uitls;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace CafeShop.Services.Services
{
    public class OrderService : IOrderService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IVoucherService _voucherService;
        private readonly IShippingService _shippingService;
        private readonly IMapper _mapper;
        private readonly ISignalRService _signalRService;
        private readonly IOrderStatusHistoryService _historyService;
        private readonly IVnPayService _vnPayService;
        private readonly IRedisCacheService _redisCache;

        public OrderService(
            IUnitOfWork unitOfWork,
            IMapper mapper,
            IVoucherService voucherService,
            IShippingService shippingService,
            ISignalRService signalRService,
            IOrderStatusHistoryService historyService,
            IVnPayService vnPayService,
            IRedisCacheService redisCache)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _voucherService = voucherService;
            _shippingService = shippingService;
            _signalRService = signalRService;
            _historyService = historyService;
            _vnPayService = vnPayService;
            _redisCache = redisCache;
        }

        private async Task InvalidateProductsCacheAsync(IEnumerable<int>? productIds)
        {
            if (productIds == null) return;
            try
            {
                foreach (var productId in productIds.Distinct())
                {
                    await _redisCache.RemoveAsync($"cafeshop:products:id:{productId}");
                }
                await _redisCache.BumpVersionAsync("products:ver");
            }
            catch
            {
                // Tránh lỗi cache ảnh hưởng luồng chính
            }
        }

        // ================= XỬ LÝ ĐẶT HÀNG (GỘP CHUNG MUA NGAY & TỪ GIỎ HÀNG) =================
        public async Task<OrderResponseDto> SubmitOrderAsync(int userId, SubmitOrderRequestDto request, string? ipAddress = null)
        {
            // 0. KIỂM TRA TRẠNG THÁI CỬA HÀNG (GIỜ MỞ CỬA & TÌNH TRẠNG NHẬN ĐƠN)
            var storeProfile = await _unitOfWork.StoreProfile.GetFirstOrDefaultAsync(x => true);
            if (storeProfile != null)
            {
                var (canAccept, reason) = storeProfile.CheckCanAcceptOrders();
                if (!canAccept)
                {
                    throw new ArgumentException(reason ?? "Cửa hàng hiện đang tạm ngưng nhận đơn hàng!");
                }
            }

            // 0.1. CHỐNG DOUBLE SUBMIT / SPAM ĐẶT HÀNG
            string checkoutLockKey = $"lock:checkout:user:{userId}";
            bool acquiredLock = await _redisCache.TryLockAsync(checkoutLockKey, TimeSpan.FromSeconds(5));
            if (!acquiredLock)
            {
                throw new ArgumentException("Yêu cầu đặt hàng của bạn đang được xử lý, vui lòng không nhấn liên tục!");
            }

            // 0.2. KIỂM TRA ĐƠN HÀNG VNPAY ĐANG CHỜ THANH TOÁN GẦN ĐÂY
            bool isVnPayPayment = string.Equals(request.PaymentMethod, PaymentMethodConstants.VNPAY, StringComparison.OrdinalIgnoreCase);
            if (isVnPayPayment)
            {
                var recentCutoff = DateTimeHelper.VietnamNow.AddMinutes(-10);
                var pendingVnPayOrder = await _unitOfWork.Order.GetFirstOrDefaultAsync(o =>
                    o.UserId == userId &&
                    o.PaymentMethod == PaymentMethodConstants.VNPAY &&
                    o.PaymentStatus == PaymentStatusConstants.Unpaid &&
                    o.CurrentStatus == OrderStatus.Pending &&
                    o.OrderDate >= recentCutoff
                );

                if (pendingVnPayOrder != null)
                {
                    throw new ArgumentException($"Bạn đang có đơn hàng #{pendingVnPayOrder.OrderId} chờ thanh toán VNPay. Vui lòng hoàn tất thanh toán hoặc hủy đơn cũ trước khi đặt đơn mới!");
                }
            }

            using var transaction = await _unitOfWork.BeginTransactionAsync();
            try
            {
                List<OrderDetail> orderDetails;
                decimal orderTotal = 0;
                Cart? cartToClear = null;

                // 1. RẼ NHÁNH XỬ LÝ MÓN ĂN & TRỪ KHO DỰA VÀO CỜ IsBuyNow
                if (request.IsBuyNow)
                {
                    if (request.Items == null || !request.Items.Any())
                        throw new ArgumentException("Vui lòng chọn ít nhất 1 sản phẩm để mua!");

                    var result = await BuildOrderDetailsFromItemsAsync(request.Items);
                    orderDetails = result.details;
                    orderTotal = result.total;
                }
                else
                {
                    var result = await BuildOrderDetailsFromCartAsync(userId);
                    orderDetails = result.details;
                    orderTotal = result.total;
                    cartToClear = result.cart;
                }

                // 2. BẢO MẬT: KIỂM TRA TÍNH TOÀN VẸN CỦA KHOẢNG CÁCH GIAO HÀNG (CHỐNG HACK)
                await ValidateDistanceIntegrityAsync(request.DistanceKm, request.AddressId, request.Latitude, request.Longitude, userId, storeProfile);

                // 3. XỬ LÝ ĐỊA CHỈ & TÍNH PHÍ SHIP
                int finalAddressId = await ResolveAddressIdAsync(
                    userId,
                    request.AddressId,
                    request.NewAddressString,
                    request.RecipientName,
                    request.Phone,
                    request.Latitude,
                    request.Longitude);

                // Truyền orderTotal vào để Service tự xét xem có được Freeship không
                decimal shippingFee = await _shippingService.CalculateFeeAsync(request.DistanceKm, orderTotal);

                // 4. XỬ LÝ VOUCHER KHUYẾN MÃI
                decimal orderDiscount = 0;
                decimal shippingDiscount = 0;
                int? voucherId = null;

                if (!string.IsNullOrEmpty(request.VoucherCode))
                {
                    var voucherResult = await _voucherService.ConsumeVoucherAsync(request.VoucherCode, userId, orderTotal, shippingFee);
                    voucherId = voucherResult.VoucherId;
                    
                    if (voucherResult.ApplyType == VoucherApplyType.SHIPPING)
                        shippingDiscount = voucherResult.DiscountAmount;
                    else
                        orderDiscount = voucherResult.DiscountAmount;
                }

                // 5. LẤY SNAPSHOT ĐỊA CHỈ & LƯU ĐƠN HÀNG VÀO DATABASE
                var finalAddress = await _unitOfWork.Address.GetFirstOrDefaultAsync(a => a.AddressId == finalAddressId);
                
                var order = new Order
                {
                    UserId = userId,
                    AddressId = finalAddressId,
                    RecipientName = finalAddress?.RecipientName,
                    Phone = finalAddress?.Phone,
                    FullAddress = finalAddress?.FullAddress,
                    DistanceKm = request.DistanceKm,
                    ShippingFee = shippingFee,
                    OrderDate = DateTimeHelper.VietnamNow,
                    CurrentStatus = OrderStatus.Pending,
                    PaymentMethod = !string.IsNullOrWhiteSpace(request.PaymentMethod) ? request.PaymentMethod.ToUpper() : PaymentMethodConstants.COD,
                    PaymentStatus = PaymentStatusConstants.Unpaid,
                    Note = request.Note,
                    VoucherId = voucherId,
                    SubTotal = orderTotal,
                    OrderDiscount = orderDiscount,
                    ShippingDiscount = shippingDiscount,
                    TotalAmount = Math.Max(0, orderTotal - orderDiscount) + Math.Max(0, shippingFee - shippingDiscount),
                    OrderDetails = orderDetails
                };

                await _unitOfWork.Order.AddAsync(order);
                await _unitOfWork.SaveAsync(); // Lưu để sinh OrderId

                // Nếu khách thanh toán từ giỏ hàng -> Xóa sạch các món trong giỏ
                if (!request.IsBuyNow && cartToClear != null)
                {
                    _unitOfWork.CartItem.RemoveRange(cartToClear.CartItems);
                }

                // Ghi lịch sử tạo đơn
                await _historyService.AddHistoryAsync(order.OrderId, OrderStatus.Pending, userId, "Khách hàng đặt đơn mới");

                // Tạo URL thanh toán VNPay TRƯỚC KHI commit transaction
                // Nếu sinh URL thất bại, transaction tự động rollback, không lưu đơn rác vào DB
                string? paymentUrl = null;
                if (isVnPayPayment)
                {
                    try
                    {
                        paymentUrl = _vnPayService.CreatePaymentUrl(order, ipAddress ?? "127.0.0.1");
                        if (string.IsNullOrWhiteSpace(paymentUrl))
                        {
                            throw new InvalidOperationException("Không thể tạo liên kết thanh toán VNPay!");
                        }
                    }
                    catch (Exception ex)
                    {
                        throw new ArgumentException($"Lỗi kết nối cổng thanh toán VNPay: {ex.Message}");
                    }
                }

                await _unitOfWork.SaveAsync();
                await transaction.CommitAsync();

                // Cập nhật Redis cache tồn kho sản phẩm sau khi trừ kho thành công
                await InvalidateProductsCacheAsync(orderDetails.Select(d => d.ProductId));

                try
                {
                    var user = await _unitOfWork.User.GetFirstOrDefaultAsync(u => u.UserId == userId);
                    string customerName = user?.FullName ?? user?.Username ?? "Khách hàng";

                    // CHỈ gửi thông báo nhận đơn cho Admin/Staff khi là phương thức COD
                    // Với đơn VNPay: chỉ thông báo nhận đơn sau khi VNPay IPN xác nhận khách đã thanh toán thành công
                    bool isCodPayment = string.Equals(order.PaymentMethod, PaymentMethodConstants.COD, StringComparison.OrdinalIgnoreCase);
                    if (isCodPayment)
                    {
                        await _signalRService.NotifyOrderEventAsync(new OrderNotificationDto
                        {
                            OrderId = order.OrderId,
                            CustomerName = customerName,
                            CustomerPhone = user?.PhoneNumber,
                            TotalAmount = order.TotalAmount,
                            PaymentMethod = order.PaymentMethod,
                            PaymentStatus = order.PaymentStatus,
                            OrderStatus = order.CurrentStatus,
                            Message = $"Khách hàng {customerName} vừa đặt đơn hàng mới #{order.OrderId} ({order.PaymentMethod} - {order.TotalAmount:N0}đ).",
                            NotificationType = NotificationTypes.NewOrder,
                            ActionUserId = userId,
                            ActionUserName = customerName,
                            CreatedAt = order.OrderDate
                        });

                        await _signalRService.NotifyNewOrderToAdminsAsync(order.OrderId, customerName);
                    }
                }
                catch { /* Ignore notification error */ }

                var response = _mapper.Map<OrderResponseDto>(order);
                response.PaymentUrl = paymentUrl;

                return response;
            }
            catch (Exception)
            {
                await transaction.RollbackAsync();
                throw;
            }
        }

    // ================= LẤY LỊCH SỬ ĐƠN HÀNG =================
        public async Task<PagedResult<OrderResponseDto>> GetMyOrdersAsync(int userId, int pageNumber, int pageSize, string? status = null)
        {
            if (pageNumber < 1) pageNumber = 1;
            if (pageSize < 1) pageSize = 10;

            System.Linq.Expressions.Expression<Func<Order, bool>> filter = x =>
                x.UserId == userId &&
                (string.IsNullOrEmpty(status) || x.CurrentStatus == status);

            var orders = await _unitOfWork.Order.GetAllAsync(
                filter: filter,
                includeProperties: "OrderDetails.Product,OrderDetails.Size,OrderDetails.OrderDetailToppings.Topping,OrderDetails.Feedbacks,User,Address,Payments,StatusHistories",
                pageSize: pageSize,
                pageNumber: pageNumber,
                orderBy: q => q.OrderByDescending(o => o.OrderDate)
            );

            var totalCount = await _unitOfWork.Order.CountAsync(filter);
            var items = _mapper.Map<List<OrderResponseDto>>(orders);

            return new PagedResult<OrderResponseDto>
            {
                Items = items,
                Total = totalCount,
                Page = pageNumber,
                PageSize = pageSize
            };
        }

        // ================= HỦY ĐƠN HÀNG =================
        public async Task CancelOrderAsync(int userId, int orderId)
        {
            using var transaction = await _unitOfWork.BeginTransactionAsync();
            try
            {
                var order = await _unitOfWork.Order.GetFirstOrDefaultAsync(
                    o => o.OrderId == orderId && o.UserId == userId,
                    includeProperties: "OrderDetails.OrderDetailToppings"
                );

                if (order == null)
                    throw new ArgumentException("Không tìm thấy đơn hàng!");

                if (order.CurrentStatus == OrderStatus.Cancelled)
                    throw new ArgumentException("Đơn hàng này đã được hủy trước đó.");

                if (order.CurrentStatus != OrderStatus.Pending)
                    throw new ArgumentException("Quán đã bắt đầu pha chế món của bạn, không thể hủy đơn!");

                // CHẶN HỦY NẾU ĐƠN HÀNG ĐÃ THANH TOÁN (VNPAY):
                // Chỉ cho phép khách tự hủy đơn COD hoặc đơn VNPay chưa thanh toán (UNPAID).
                // Nếu đã thanh toán thành công (PAID): Khách muốn hủy phải gọi Hotline/nhắn tin quán để nhân viên vào Admin hủy và hoàn tiền.
                if (string.Equals(order.PaymentStatus, PaymentStatusConstants.Paid, StringComparison.OrdinalIgnoreCase))
                {
                    throw new ArgumentException("Đơn hàng đã được thanh toán thành công. Quý khách vui lòng liên hệ Hotline quán để được hỗ trợ hủy đơn và hoàn tiền!");
                }

                await RestoreStockAsync(order.OrderDetails);
                await RestoreVoucherUsageAsync(userId, order.VoucherId);

                order.CurrentStatus = OrderStatus.Cancelled;
                _unitOfWork.Order.Update(order);
                
                // Ghi lịch sử hủy đơn
                await _historyService.AddHistoryAsync(order.OrderId, OrderStatus.Cancelled, userId, "Khách hàng hủy đơn");

                await _unitOfWork.SaveAsync();
                await transaction.CommitAsync();

                // Cập nhật Redis cache tồn kho sản phẩm sau khi hoàn kho thành công
                await InvalidateProductsCacheAsync(order.OrderDetails?.Select(d => d.ProductId));

                try
                {
                    // Chỉ gửi thông báo hủy đơn cho Admin/Staff nếu trước đó Admin/Staff đã nhận thông báo đơn này (đơn COD hoặc đơn đã thanh toán)
                    bool shouldNotifyAdmin = string.Equals(order.PaymentMethod, PaymentMethodConstants.COD, StringComparison.OrdinalIgnoreCase) ||
                                             string.Equals(order.PaymentStatus, PaymentStatusConstants.Paid, StringComparison.OrdinalIgnoreCase);

                    if (shouldNotifyAdmin)
                    {
                        var user = await _unitOfWork.User.GetFirstOrDefaultAsync(u => u.UserId == userId);
                        string customerName = user?.FullName ?? user?.Username ?? "Khách hàng";

                        await _signalRService.NotifyOrderEventAsync(new OrderNotificationDto
                        {
                            OrderId = order.OrderId,
                            CustomerName = customerName,
                            CustomerPhone = user?.PhoneNumber,
                            TotalAmount = order.TotalAmount,
                            PaymentMethod = order.PaymentMethod,
                            PaymentStatus = order.PaymentStatus,
                            OrderStatus = OrderStatus.Cancelled,
                            Message = $"Khách hàng {customerName} đã hủy đơn hàng #{order.OrderId}.",
                            NotificationType = NotificationTypes.OrderCancelled,
                            ActionUserId = userId,
                            ActionUserName = customerName,
                            CreatedAt = DateTimeHelper.VietnamNow
                        });
                    }
                }
                catch { /* Ignore notification error */ }
            }
            catch
            {
                await transaction.RollbackAsync();
                throw;
            }
        }


        // ================= CÁC HÀM HELPER XỬ LÝ LOGIC BÊN TRONG ==================
        // =========================================================================

        private async Task<int> ResolveAddressIdAsync(int userId, int? addressId, string? newAddressString, string? recipientName, string? phone, double? latitude, double? longitude)
        {
            // 1. Trường hợp dùng địa chỉ đã lưu (AddressId)
            if (addressId.HasValue && addressId.Value > 0)
            {
                var address = await _unitOfWork.Address.GetFirstOrDefaultAsync(a => a.AddressId == addressId.Value && a.UserId == userId);
                if (address == null) throw new ArgumentException("Địa chỉ giao hàng không hợp lệ!");
                return address.AddressId;
            }

            // 2. Trường hợp tạo địa chỉ mới
            if (!string.IsNullOrEmpty(newAddressString))
            {
                if (latitude == null || longitude == null)
                    throw new ArgumentException("Hệ thống không nhận diện được tọa độ (Vĩ độ/Kinh độ) của địa chỉ mới này trên bản đồ!");

                var newAddress = new Address
                {
                    UserId = userId,
                    FullAddress = newAddressString,
                    RecipientName = recipientName ?? "Khách hàng",
                    Phone = phone ?? "",
                    Latitude = latitude.Value,
                    Longitude = longitude.Value,
                    IsDefault = false
                };
                await _unitOfWork.Address.AddAsync(newAddress);
                await _unitOfWork.SaveAsync();
                return newAddress.AddressId;
            }

            throw new ArgumentException("Vui lòng chọn hoặc nhập địa chỉ giao hàng!");
        }

        // --- CÁC HÀM BẢO MẬT & XỬ LÝ MAPBOX ---
        private double CalculateStraightDistance(double lat1, double lon1, double lat2, double lon2)
        {
            var d1 = lat1 * (Math.PI / 180.0);
            var num1 = lon1 * (Math.PI / 180.0);
            var d2 = lat2 * (Math.PI / 180.0);
            var num2 = lon2 * (Math.PI / 180.0) - num1;
            var d3 = Math.Pow(Math.Sin((d2 - d1) / 2.0), 2.0) +
                     Math.Cos(d1) * Math.Cos(d2) * Math.Pow(Math.Sin(num2 / 2.0), 2.0);
            return 6371 * (2.0 * Math.Atan2(Math.Sqrt(d3), Math.Sqrt(1.0 - d3)));
        }

        private async Task ValidateDistanceIntegrityAsync(
            double reportedDistanceKm,
            int? addressId,
            double? newLat,
            double? newLng,
            int userId,
            StoreProfile? storeProfile = null)
        {
            storeProfile ??= await _unitOfWork.StoreProfile.GetFirstOrDefaultAsync(x => true);
            if (storeProfile == null || (storeProfile.Latitude == 0 && storeProfile.Longitude == 0))
            {
                return;
            }

            double targetLat = 0, targetLng = 0;

            if (newLat.HasValue && newLng.HasValue)
            {
                targetLat = newLat.Value;
                targetLng = newLng.Value;
            }
            else if (addressId.HasValue)
            {
                var address = await _unitOfWork.Address.GetFirstOrDefaultAsync(a => a.AddressId == addressId.Value && a.UserId == userId);
                if (address != null)
                {
                    targetLat = address.Latitude;
                    targetLng = address.Longitude;
                }
                else return;
            }
            else return;

            double straightDistance = CalculateStraightDistance(storeProfile.Latitude, storeProfile.Longitude, targetLat, targetLng);

            // Trừ hao 200m sai số bản đồ
            if (reportedDistanceKm < (straightDistance - 0.2))
            {
                throw new ArgumentException($"Dữ liệu khoảng cách bị sai lệch! (Thực tế không thể nhỏ hơn {Math.Round(straightDistance, 1)}km). Vui lòng thử lại!");
            }
        }

        // --- HOÀN KHO KHI HỦY ĐƠN (ĐỐI XỨNG VỚI LOGIC TRỪ KHO LÚC ĐẶT) ---
        private async Task RestoreStockAsync(ICollection<OrderDetail>? orderDetails)
        {
            if (orderDetails == null || !orderDetails.Any())
                return;

            var sizeDetails = orderDetails.Where(d => d.SizeId.HasValue && d.SizeId.Value > 0).ToList();
            var noSizeProductIds = orderDetails.Where(d => !d.SizeId.HasValue || d.SizeId.Value <= 0).Select(d => d.ProductId).Distinct().ToList();

            var productSizesDict = sizeDetails.Any()
                ? (await _unitOfWork.ProductSize.GetAllAsync(ps =>
                    sizeDetails.Select(d => d.ProductId).Contains(ps.ProductId) &&
                    sizeDetails.Select(d => d.SizeId!.Value).Contains(ps.SizeId)))
                    .ToDictionary(ps => (ps.ProductId, ps.SizeId))
                : new Dictionary<(int, int), ProductSize>();

            var productsDict = noSizeProductIds.Any()
                ? (await _unitOfWork.Product.GetAllAsync(p => noSizeProductIds.Contains(p.ProductId)))
                    .ToDictionary(p => p.ProductId)
                : new Dictionary<int, Product>();

            var allToppingIds = orderDetails
                .Where(d => d.OrderDetailToppings != null)
                .SelectMany(d => d.OrderDetailToppings!)
                .Select(t => t.ToppingId)
                .Distinct()
                .ToList();

            var toppingsDict = allToppingIds.Any()
                ? (await _unitOfWork.Topping.GetAllAsync(t => allToppingIds.Contains(t.ToppingId)))
                    .ToDictionary(t => t.ToppingId)
                : new Dictionary<int, Topping>();

            foreach (var detail in orderDetails)
            {
                int qty = detail.Quantity > 0 ? detail.Quantity : 1;

                if (detail.SizeId.HasValue && detail.SizeId.Value > 0)
                {
                    if (productSizesDict.TryGetValue((detail.ProductId, detail.SizeId.Value), out var productSize))
                    {
                        productSize.StockQuantity += qty;
                        _unitOfWork.ProductSize.Update(productSize);
                    }
                }
                else
                {
                    if (productsDict.TryGetValue(detail.ProductId, out var product))
                    {
                        product.StockQuantity += qty;
                        _unitOfWork.Product.Update(product);
                    }
                }

                if (detail.OrderDetailToppings == null)
                    continue;

                foreach (var toppingLine in detail.OrderDetailToppings)
                {
                    if (toppingsDict.TryGetValue(toppingLine.ToppingId, out var topping))
                    {
                        int toppingQty = toppingLine.Quantity > 0 ? toppingLine.Quantity : 1;
                        topping.StockQuantity += toppingQty * qty;
                        _unitOfWork.Topping.Update(topping);
                    }
                }
            }
        }

        private async Task RestoreVoucherUsageAsync(int userId, int? voucherId)
        {
            if (!voucherId.HasValue || voucherId.Value <= 0)
                return;

            var voucher = await _unitOfWork.Voucher.GetFirstOrDefaultAsync(v => v.VoucherId == voucherId.Value);
            if (voucher == null)
                return;

            if (voucher.UsedCount > 0)
            {
                voucher.UsedCount -= 1;
                _unitOfWork.Voucher.Update(voucher);
            }

            if (!VoucherTypeTarget.IsUser(voucher.TargetType))
                return;

            var userVoucher = await _unitOfWork.UserVoucher.GetFirstOrDefaultAsync(
                uv => uv.UserId == userId && uv.VoucherId == voucher.VoucherId
            );

            if (userVoucher != null && userVoucher.UsedCount > 0)
            {
                userVoucher.UsedCount -= 1;
                _unitOfWork.UserVoucher.Update(userVoucher);
            }
        }

        // --- CÁC HÀM BUILD ĐƠN HÀNG VÀ TRỪ KHO ---
        private async Task<(List<OrderDetail> details, decimal total, Cart cart)> BuildOrderDetailsFromCartAsync(int userId)
        {
            var cart = await _unitOfWork.Cart.GetFirstOrDefaultAsync(
                c => c.UserId == userId && c.Status == CartStatus.Active,
                includeProperties: "CartItems.Product,CartItems.Size,CartItems.CartItemToppings.Topping"
            );

            if (cart == null || !cart.CartItems.Any())
                throw new ArgumentException("Giỏ hàng trống!");

            decimal total = 0;
            var details = new List<OrderDetail>();

            // Batch load ProductSize để tránh N+1 query
            var sizeItems = cart.CartItems.Where(ci => ci.SizeId.HasValue && ci.SizeId.Value > 0).ToList();
            var sizeProductIds = sizeItems.Select(ci => ci.ProductId).Distinct().ToList();
            var sizeIds = sizeItems.Select(ci => ci.SizeId!.Value).Distinct().ToList();

            var productSizesDict = sizeIds.Any()
                ? (await _unitOfWork.ProductSize.GetAllAsync(
                    ps => sizeProductIds.Contains(ps.ProductId) && sizeIds.Contains(ps.SizeId),
                    includeProperties: "Size"
                )).ToDictionary(ps => (ps.ProductId, ps.SizeId))
                : new Dictionary<(int, int), ProductSize>();

            foreach (var cartItem in cart.CartItems)
            {
                // 1. Trừ kho Sản phẩm / Size
                if (cartItem.SizeId.HasValue && cartItem.SizeId.Value > 0)
                {
                    if (!productSizesDict.TryGetValue((cartItem.ProductId, cartItem.SizeId.Value), out var productSize))
                        throw new ArgumentException($"Sản phẩm '{cartItem.Product.Name}' không hỗ trợ kích cỡ này!");

                    if (productSize.StockQuantity < cartItem.Quantity)
                        throw new ArgumentException($"Sản phẩm '{cartItem.Product.Name}' (Size {productSize.Size?.Name ?? cartItem.Size?.Name}) chỉ còn {productSize.StockQuantity} ly!");

                    productSize.StockQuantity -= cartItem.Quantity;
                    _unitOfWork.ProductSize.Update(productSize);
                }
                else
                {
                    if (cartItem.Product.StockQuantity < cartItem.Quantity)
                        throw new ArgumentException($"Sản phẩm '{cartItem.Product.Name}' chỉ còn {cartItem.Product.StockQuantity} phần!");

                    cartItem.Product.StockQuantity -= cartItem.Quantity;
                    _unitOfWork.Product.Update(cartItem.Product);
                }

                // 2. Trừ kho Topping
                foreach (var cartTopping in cartItem.CartItemToppings)
                {
                    int totalToppingNeeded = cartTopping.Quantity * cartItem.Quantity;
                    if (cartTopping.Topping.StockQuantity < totalToppingNeeded)
                        throw new ArgumentException($"Topping '{cartTopping.Topping.Name}' không đủ số lượng!");

                    cartTopping.Topping.StockQuantity -= totalToppingNeeded;
                    _unitOfWork.Topping.Update(cartTopping.Topping);
                }

                var orderDetail = new OrderDetail
                {
                    ProductId = cartItem.ProductId,
                    SizeId = cartItem.SizeId,
                    Quantity = cartItem.Quantity,
                    UnitPrice = cartItem.UnitPrice,
                    OrderDetailToppings = cartItem.CartItemToppings.Select(t => new OrderDetailTopping
                    {
                        ToppingId = t.ToppingId,
                        Quantity = t.Quantity,
                        UnitPrice = t.UnitPrice
                    }).ToList()
                };
                total += (orderDetail.UnitPrice * orderDetail.Quantity);
                details.Add(orderDetail);
            }

            return (details, total, cart);
        }

        private async Task<(List<OrderDetail> details, decimal total)> BuildOrderDetailsFromItemsAsync(List<CreateOrderDetailDto> items)
        {
            decimal total = 0;
            var details = new List<OrderDetail>();

            var productIds = items.Select(i => i.ProductId).Distinct().ToList();
            var sizeIds = items.Where(i => i.SizeId.HasValue && i.SizeId.Value > 0).Select(i => i.SizeId!.Value).Distinct().ToList();
            var toppingIds = items.Where(i => i.Toppings != null)
                .SelectMany(i => i.Toppings!)
                .Select(t => t.ToppingId)
                .Distinct()
                .ToList();

            var productsDict = (await _unitOfWork.Product.GetAllAsync(p => productIds.Contains(p.ProductId) && !p.IsDeleted))
                .ToDictionary(p => p.ProductId);

            var productSizesDict = sizeIds.Any()
                ? (await _unitOfWork.ProductSize.GetAllAsync(
                    ps => productIds.Contains(ps.ProductId) && sizeIds.Contains(ps.SizeId),
                    includeProperties: "Size"
                )).ToDictionary(ps => (ps.ProductId, ps.SizeId))
                : new Dictionary<(int, int), ProductSize>();

            var toppingsDict = toppingIds.Any()
                ? (await _unitOfWork.Topping.GetAllAsync(t => toppingIds.Contains(t.ToppingId) && !t.IsDeleted))
                    .ToDictionary(t => t.ToppingId)
                : new Dictionary<int, Topping>();

            foreach (var item in items)
            {
                int qty = item.Quantity > 0 ? item.Quantity : 1;
                decimal unitPrice = 0;

                if (!productsDict.TryGetValue(item.ProductId, out var product) || !product.IsAvailable)
                    throw new ArgumentException($"Sản phẩm có ID {item.ProductId} không tồn tại hoặc đã ngừng bán!");

                unitPrice = product.BasePrice;

                // 1. Trừ kho Sản phẩm / Size
                if (item.SizeId.HasValue && item.SizeId.Value > 0)
                {
                    if (!productSizesDict.TryGetValue((item.ProductId, item.SizeId.Value), out var productSize))
                        throw new ArgumentException($"Sản phẩm '{product.Name}' không hỗ trợ kích cỡ này!");

                    if (productSize.StockQuantity < qty)
                        throw new ArgumentException($"Sản phẩm '{product.Name}' (Size {productSize.Size?.Name ?? "đã chọn"}) chỉ còn {productSize.StockQuantity} ly!");

                    if (productSize.Price.HasValue) unitPrice = productSize.Price.Value;

                    productSize.StockQuantity -= qty;
                    _unitOfWork.ProductSize.Update(productSize);
                }
                else
                {
                    if (product.StockQuantity < qty)
                        throw new ArgumentException($"Sản phẩm '{product.Name}' chỉ còn {product.StockQuantity} phần!");

                    product.StockQuantity -= qty;
                    _unitOfWork.Product.Update(product);
                }

                // 2. Trừ kho Topping
                var orderDetailToppings = new List<OrderDetailTopping>();
                if (item.Toppings != null && item.Toppings.Any())
                {
                    foreach (var top in item.Toppings)
                    {
                        if (toppingsDict.TryGetValue(top.ToppingId, out var toppingInfo) && toppingInfo.IsAvailable)
                        {
                            int totalToppingNeeded = top.Quantity * qty;
                            if (toppingInfo.StockQuantity < totalToppingNeeded)
                                throw new ArgumentException($"Topping '{toppingInfo.Name}' chỉ còn {toppingInfo.StockQuantity} phần!");

                            decimal toppingPrice = (decimal)(toppingInfo.Price ?? 0) * top.Quantity;
                            unitPrice += toppingPrice;

                            toppingInfo.StockQuantity -= totalToppingNeeded;
                            _unitOfWork.Topping.Update(toppingInfo);

                            orderDetailToppings.Add(new OrderDetailTopping
                            {
                                ToppingId = toppingInfo.ToppingId,
                                Quantity = top.Quantity,
                                UnitPrice = toppingPrice
                            });
                        }
                    }
                }

                details.Add(new OrderDetail
                {
                    ProductId = item.ProductId,
                    SizeId = item.SizeId,
                    Quantity = qty,
                    UnitPrice = unitPrice,
                    OrderDetailToppings = orderDetailToppings
                });

                total += (unitPrice * qty);
            }

            return (details, total);
        }
    }
}