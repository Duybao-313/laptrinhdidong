using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MiniSupermarket.API.Data;
using MiniSupermarket.API.Models;

namespace MiniSupermarket.API.Controllers
{
	[Route("api/[controller]")] // Định tuyến cơ sở: /api/orders
	[ApiController]
	[Authorize]
	public class OrdersController : ControllerBase
	{
		private const string WalkInCustomerPhone = "0000000000";

		private readonly SupermarketDbContext _context;

		public OrdersController(SupermarketDbContext context)
		{
			_context = context;
		}

		// 1. CHECKOUT: Thanh toán quầy POS (POST /api/orders/checkout) — Admin và Cashier
		[HttpPost("checkout")]
		[Authorize(Roles = "Admin,Cashier")]
		public async Task<IActionResult> Checkout([FromBody] CheckoutRequestDto request)
		{
			if (request.Items == null || request.Items.Count == 0)
			{
				return BadRequest(new { message = "Giỏ hàng đang trống!" });
			}

			if (request.Items.Any(i => i.Quantity <= 0))
			{
				return BadRequest(new { message = "Số lượng sản phẩm phải lớn hơn 0!" });
			}

			// Lấy nhân viên thu ngân từ Token đang đăng nhập
			string username = User.Identity?.Name ?? request.CashierUsername;
			var cashier = await _context.Users.FirstOrDefaultAsync(u => u.Username == username && u.IsActive);
			if (cashier == null)
			{
				return Unauthorized(new { message = "Không xác định được nhân viên thu ngân đang đăng nhập!" });
			}

			Customer? customer;
			string phone = request.CustomerPhone?.Trim() ?? string.Empty;

			if (string.IsNullOrEmpty(phone))
			{
				// Khách vãng lai: dùng bản ghi khách hàng mặc định, tạo mới nếu chưa có
				customer = await _context.Customers.FirstOrDefaultAsync(c => c.PhoneNumber == WalkInCustomerPhone);
				if (customer == null)
				{
					customer = new Customer
					{
						CustomerName = "Khách vãng lai",
						PhoneNumber = WalkInCustomerPhone,
						Address = string.Empty,
						RewardPoints = 0,
						MembershipRank = "Chuẩn"
					};
					_context.Customers.Add(customer);
				}
			}
			else
			{
				customer = await _context.Customers.FirstOrDefaultAsync(c => c.PhoneNumber == phone);
				if (customer == null)
				{
					return BadRequest(new { message = $"Không tìm thấy khách hàng có số điện thoại {phone}!" });
				}
			}

			// Gom nhóm theo ProductId để kiểm tra tồn kho chính xác
			var productIds = request.Items.Select(i => i.ProductId).Distinct().ToList();
			var products = await _context.Products.Where(p => productIds.Contains(p.ProductId)).ToListAsync();

			var missingIds = productIds.Except(products.Select(p => p.ProductId)).ToList();
			if (missingIds.Count > 0)
			{
				return BadRequest(new { message = $"Một số sản phẩm không tồn tại trong hệ thống: {string.Join(", ", missingIds)}" });
			}

			var orderDetails = new List<OrderDetail>();
			decimal totalAmount = 0m;

			foreach (var item in request.Items)
			{
				var product = products.First(p => p.ProductId == item.ProductId);
				if (product.StockQuantity < item.Quantity)
				{
					return BadRequest(new { message = $"Sản phẩm '{product.ProductName}' không đủ tồn kho (còn {product.StockQuantity})." });
				}

				orderDetails.Add(new OrderDetail
				{
					ProductId = product.ProductId,
					Quantity = item.Quantity,
					UnitPrice = product.Price
				});
				totalAmount += product.Price * item.Quantity;
			}

			var order = new Order
			{
				OrderCode = $"HD{DateTime.Now:yyyyMMddHHmmssfff}",
				Customer = customer,
				UserId = cashier.UserId,
				OrderDate = DateTime.Now,
				TotalAmount = totalAmount,
				PaymentMethod = "Tiền mặt",
				Status = "Hoàn thành",
				OrderDetails = orderDetails
			};

			await using var transaction = await _context.Database.BeginTransactionAsync();
			try
			{
				// Trừ tồn kho theo từng sản phẩm trong giỏ
				foreach (var item in request.Items.GroupBy(i => i.ProductId))
				{
					var product = products.First(p => p.ProductId == item.Key);
					product.StockQuantity -= item.Sum(x => x.Quantity);
				}

				// Cộng điểm tích lũy cho khách hàng thành viên (1 điểm cho mỗi 1.000đ)
				if (customer.PhoneNumber != WalkInCustomerPhone)
				{
					customer.RewardPoints += (int)(totalAmount / 1000m);
				}

				_context.Orders.Add(order);
				await _context.SaveChangesAsync();
				await transaction.CommitAsync();
			}
			catch (Exception)
			{
				await transaction.RollbackAsync();
				throw;
			}

			return Ok(new
			{
				orderId = order.OrderId,
				orderCode = order.OrderCode,
				totalAmount = order.TotalAmount,
				customerName = customer.CustomerName,
				rewardPoints = customer.RewardPoints
			});
		}

		// 2. REPORT: Thống kê nhanh doanh thu theo ngày (GET /api/orders/report?date=yyyy-MM-dd) — chỉ Admin
		[HttpGet("report")]
		[Authorize(Roles = "Admin")]
		public async Task<IActionResult> GetDailyReport([FromQuery] DateTime? date)
		{
			DateTime day = (date ?? DateTime.Today).Date;
			DateTime nextDay = day.AddDays(1);

			var ordersInDay = _context.Orders
				.AsNoTracking()
				.Where(o => o.OrderDate >= day && o.OrderDate < nextDay && o.Status != "Đã hủy");

			int totalOrders = await ordersInDay.CountAsync();
			decimal totalRevenue = await ordersInDay.SumAsync(o => (decimal?)o.TotalAmount) ?? 0m;

			var bestSeller = await _context.OrderDetails
				.AsNoTracking()
				.Where(d => d.Order != null && d.Order.OrderDate >= day && d.Order.OrderDate < nextDay && d.Order.Status != "Đã hủy")
				.GroupBy(d => new { d.ProductId, ProductName = d.Product != null ? d.Product.ProductName : string.Empty })
				.Select(g => new
				{
					g.Key.ProductName,
					Quantity = g.Sum(x => x.Quantity),
					Revenue = g.Sum(x => x.Quantity * x.UnitPrice)
				})
				.OrderByDescending(x => x.Quantity)
				.ThenByDescending(x => x.Revenue)
				.FirstOrDefaultAsync();

			return Ok(new
			{
				date = day.ToString("yyyy-MM-dd"),
				totalOrders,
				totalRevenue,
				bestSellerName = bestSeller?.ProductName ?? string.Empty,
				bestSellerQuantity = bestSeller?.Quantity ?? 0,
				bestSellerRevenue = bestSeller?.Revenue ?? 0m
			});
		}

	}

	public class CheckoutRequestDto
	{
		public string CashierUsername { get; set; } = string.Empty;
		public string? CustomerPhone { get; set; }
		public List<CheckoutItemDto> Items { get; set; } = new();
	}

	public class CheckoutItemDto
	{
		public int ProductId { get; set; }
		public int Quantity { get; set; }
		public decimal UnitPrice { get; set; }
	}
}
