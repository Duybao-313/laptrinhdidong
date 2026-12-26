using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MiniSupermarket.API.Data;
using MiniSupermarket.API.Helpers;
using MiniSupermarket.API.Models;

namespace MiniSupermarket.API.Controllers
{
	[Route("api/[controller]")] // Định tuyến cơ sở: /api/users
	[ApiController]
	[Authorize(Roles = "Admin")] // Chỉ quản trị viên mới được quản lý tài khoản
	public class UsersController : ControllerBase
	{
		private const string DefaultPassword = "123456";
		private static readonly string[] ValidRoles = { "Admin", "Cashier", "Warehouse" };

		private readonly SupermarketDbContext _context;

		public UsersController(SupermarketDbContext context)
		{
			_context = context;
		}

		// 1. READ: Lấy danh sách nhân viên (GET /api/users)
		[HttpGet]
		public async Task<IActionResult> GetAll()
		{
			var list = await _context.Users
				.AsNoTracking()
				.OrderBy(u => u.UserId)
				.Select(u => new UserViewDto
				{
					UserId = u.UserId,
					Username = u.Username,
					FullName = u.FullName,
					Role = u.Role,
					IsActive = u.IsActive
				})
				.ToListAsync();

			return Ok(list);
		}

		// 2. CREATE: Thêm tài khoản nhân viên mới (POST /api/users)
		[HttpPost]
		public async Task<IActionResult> Create([FromBody] CreateUserRequest request)
		{
			if (!ModelState.IsValid)
			{
				return BadRequest(ModelState);
			}

			if (string.IsNullOrWhiteSpace(request.Username) || string.IsNullOrWhiteSpace(request.Password) || string.IsNullOrWhiteSpace(request.FullName))
			{
				return BadRequest(new { message = "Tên đăng nhập, mật khẩu và họ tên không được để trống!" });
			}

			if (!ValidRoles.Contains(request.Role))
			{
				return BadRequest(new { message = "Vai trò không hợp lệ! Chỉ chấp nhận Admin, Cashier hoặc Warehouse." });
			}

			if (await _context.Users.AnyAsync(u => u.Username == request.Username))
			{
				return Conflict(new { message = "Tên đăng nhập đã tồn tại trong hệ thống!" });
			}

			var user = new User
			{
				Username = request.Username.Trim(),
				PasswordHash = PasswordHelper.HashPassword(request.Password.Trim()),
				FullName = request.FullName.Trim(),
				Role = request.Role,
				IsActive = true
			};

			_context.Users.Add(user);
			await _context.SaveChangesAsync();

			return CreatedAtAction(nameof(GetAll), new { id = user.UserId }, new UserViewDto
			{
				UserId = user.UserId,
				Username = user.Username,
				FullName = user.FullName,
				Role = user.Role,
				IsActive = user.IsActive
			});
		}

		// 3. RESET PASSWORD: Đặt lại mật khẩu về mặc định 123456 (POST /api/users/{id}/reset-password)
		[HttpPost("{id:int}/reset-password")]
		public async Task<IActionResult> ResetPassword(int id)
		{
			var user = await _context.Users.FindAsync(id);
			if (user == null)
			{
				return NotFound(new { message = "Không tìm thấy tài khoản cần đặt lại mật khẩu!" });
			}

			user.PasswordHash = PasswordHelper.HashPassword(DefaultPassword);
			await _context.SaveChangesAsync();

			return Ok(new { message = $"Mật khẩu của tài khoản '{user.Username}' đã được đặt lại về {DefaultPassword}." });
		}

		// 4. TOGGLE LOCK: Khóa / mở khóa tài khoản (PUT /api/users/{id}/toggle-lock)
		[HttpPut("{id:int}/toggle-lock")]
		public async Task<IActionResult> ToggleLock(int id)
		{
			var user = await _context.Users.FindAsync(id);
			if (user == null)
			{
				return NotFound(new { message = "Không tìm thấy tài khoản cần khóa/mở khóa!" });
			}

			string currentUsername = User.Identity?.Name ?? string.Empty;

			// Không cho phép quản trị viên tự khóa chính tài khoản đang đăng nhập
			if (user.IsActive && string.Equals(user.Username, currentUsername, StringComparison.OrdinalIgnoreCase))
			{
				return BadRequest(new { message = "Bạn không thể tự khóa tài khoản đang đăng nhập!" });
			}

			// Không khóa tài khoản Admin đang hoạt động cuối cùng của hệ thống
			if (user.IsActive && string.Equals(user.Role, "Admin", StringComparison.OrdinalIgnoreCase))
			{
				int activeAdmins = await _context.Users.CountAsync(u => u.Role == "Admin" && u.IsActive);
				if (activeAdmins <= 1)
				{
					return BadRequest(new { message = "Không thể khóa tài khoản Admin đang hoạt động cuối cùng!" });
				}
			}

			user.IsActive = !user.IsActive;
			await _context.SaveChangesAsync();

			return Ok(new
			{
				userId = user.UserId,
				username = user.Username,
				isActive = user.IsActive,
				message = user.IsActive ? "Đã mở khóa tài khoản!" : "Đã khóa tài khoản!"
			});
		}
	}

	public class UserViewDto
	{
		public int UserId { get; set; }
		public string Username { get; set; } = string.Empty;
		public string FullName { get; set; } = string.Empty;
		public string Role { get; set; } = string.Empty;
		public bool IsActive { get; set; }
	}

	public class CreateUserRequest
	{
		public string Username { get; set; } = string.Empty;
		public string Password { get; set; } = string.Empty;
		public string FullName { get; set; } = string.Empty;
		public string Role { get; set; } = "Cashier";
	}
}
