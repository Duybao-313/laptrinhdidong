using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MiniSupermarket.API.Data;
using MiniSupermarket.API.Models;

namespace MiniSupermarket.API.Controllers
{
	[Route("api/[controller]")] // Định tuyến cơ sở: /api/customers
	[ApiController]
	[Authorize(Roles = "Admin,Cashier")] // Cashier chỉ được ĐỌC dữ liệu khách hàng (POS tra cứu tích điểm); mọi thao tác ghi chỉ Admin
	public class CustomersController : ControllerBase
	{
		private readonly SupermarketDbContext _context;

		// Tiêm DbContext thông qua Constructor Injection
		public CustomersController(SupermarketDbContext context)
		{
			_context = context;
		}

		// 1. READ: Lấy toàn bộ danh sách khách hàng từ SQL Server (GET /api/customers)
		[HttpGet]
		public async Task<IActionResult> GetAll()
		{
			var list = await _context.Customers.AsNoTracking().ToListAsync();
			return Ok(list);
		}

		// 2. READ: Lấy chi tiết một khách hàng theo ID (GET /api/customers/{id})
		[HttpGet("{id}")]
		public async Task<IActionResult> GetById(int id)
		{
			var customer = await _context.Customers.FindAsync(id);

			if (customer == null)
			{
				return NotFound(new { message = "Không tìm thấy khách hàng!" });
			}

			return Ok(customer);
		}

		// 2b. READ: Tra cứu khách hàng theo đúng số điện thoại (GET /api/customers/phone/{phone}) cho màn hình POS
		[HttpGet("phone/{phone}")]
		public async Task<IActionResult> GetByPhone(string phone)
		{
			var customer = await _context.Customers.AsNoTracking().FirstOrDefaultAsync(c => c.PhoneNumber == phone);

			if (customer == null)
			{
				return NotFound(new { message = "Không tìm thấy khách hàng với số điện thoại này!" });
			}

			return Ok(customer);
		}

		// 3. SEARCH: Tìm kiếm khách hàng theo Tên hoặc Số điện thoại (GET /api/customers/search?keyword=...)
		[HttpGet("search")]
		public async Task<IActionResult> Search([FromQuery] string keyword)
		{
			if (string.IsNullOrWhiteSpace(keyword))
			{
				return BadRequest(new { message = "Vui lòng nhập tên hoặc số điện thoại cần tìm!" });
			}

			// EF Core dịch biểu thức LINQ thành câu lệnh SQL LIKE trên SQL Server
			var result = await _context.Customers
				.Where(c => c.CustomerName.Contains(keyword) || c.PhoneNumber.Contains(keyword))
				.ToListAsync();

			return Ok(result);
		}

		// 4. CREATE: Thêm mới khách hàng (POST /api/customers) — chỉ Admin
		[HttpPost]
		[Authorize(Roles = "Admin")]
		public async Task<IActionResult> Create([FromBody] Customer newCustomer)
		{
			if (!ModelState.IsValid)
			{
				return BadRequest(ModelState);
			}

			// Kiểm tra trùng số điện thoại trước khi ghi xuống SQL Server
			if (await _context.Customers.AnyAsync(c => c.PhoneNumber == newCustomer.PhoneNumber))
			{
				return Conflict(new { message = "Số điện thoại này đã tồn tại trong hệ thống!" });
			}

			_context.Customers.Add(newCustomer);
			await _context.SaveChangesAsync();

			return CreatedAtAction(nameof(GetById), new { id = newCustomer.CustomerId }, newCustomer);
		}

		// 5. UPDATE: Cập nhật thông tin khách hàng (PUT /api/customers/{id}) — chỉ Admin
		[HttpPut("{id}")]
		[Authorize(Roles = "Admin")]
		public async Task<IActionResult> Update(int id, [FromBody] Customer updateCustomer)
		{
			if (!ModelState.IsValid)
			{
				return BadRequest(ModelState);
			}

			var customer = await _context.Customers.FindAsync(id);

			if (customer == null)
			{
				return NotFound(new { message = "Không tìm thấy khách hàng cần sửa!" });
			}

			// Đảm bảo số điện thoại mới không trùng với khách hàng khác
			if (await _context.Customers.AnyAsync(c => c.CustomerId != id && c.PhoneNumber == updateCustomer.PhoneNumber))
			{
				return Conflict(new { message = "Số điện thoại này đã được dùng bởi khách hàng khác!" });
			}

			customer.CustomerName = updateCustomer.CustomerName;
			customer.PhoneNumber = updateCustomer.PhoneNumber;
			customer.Address = updateCustomer.Address;
			customer.RewardPoints = updateCustomer.RewardPoints;
			customer.MembershipRank = updateCustomer.MembershipRank;
			await _context.SaveChangesAsync();

			return NoContent();
		}

		// 6. DELETE: Chỉ tài khoản có Role = Admin mới được phép xóa khách hàng
		[HttpDelete("{id}")]
		[Authorize(Roles = "Admin")]
		public async Task<IActionResult> Delete(int id)
		{
			var customer = await _context.Customers.FindAsync(id);

			if (customer == null)
			{
				return NotFound(new { message = "Không tìm thấy khách hàng cần xóa!" });
			}

			_context.Customers.Remove(customer);
			await _context.SaveChangesAsync();

			return NoContent();
		}
	}
}
