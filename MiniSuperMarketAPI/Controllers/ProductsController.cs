using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MiniSupermarket.API.Data;
using MiniSupermarket.API.Models;

namespace MiniSupermarket.API.Controllers
{
	[Route("api/[controller]")] // Định tuyến cơ sở: /api/products
	[ApiController]
	[Authorize] // Cả 3 vai trò Admin, Cashier, Warehouse đều cần đọc danh mục sản phẩm
	public class ProductsController : ControllerBase
	{
		private readonly SupermarketDbContext _context;

		public ProductsController(SupermarketDbContext context)
		{
			_context = context;
		}

		// 1. READ: Lấy danh sách sản phẩm, lọc theo nhóm hàng nếu có (GET /api/products?categoryId=...)
		[HttpGet]
		public async Task<IActionResult> GetAll([FromQuery] int? categoryId)
		{
			var query = _context.Products.AsNoTracking().AsQueryable();

			if (categoryId.HasValue)
			{
				query = query.Where(p => p.CategoryId == categoryId.Value);
			}

			var list = await ProjectProducts(query.OrderBy(p => p.ProductId)).ToListAsync();
			return Ok(list);
		}

		// 2. READ: Lấy chi tiết một sản phẩm theo ID (GET /api/products/{id})
		[HttpGet("{id:int}")]
		public async Task<IActionResult> GetById(int id)
		{
			var product = await ProjectProducts(_context.Products.AsNoTracking().Where(p => p.ProductId == id))
				.FirstOrDefaultAsync();

			if (product == null)
			{
				return NotFound(new { message = "Không tìm thấy sản phẩm trong CSDL!" });
			}

			return Ok(product);
		}

		// 3. READ: Tra cứu nhanh sản phẩm theo mã vạch cho màn hình POS (GET /api/products/barcode/{barcode})
		[HttpGet("barcode/{barcode}")]
		public async Task<IActionResult> GetByBarcode(string barcode)
		{
			var product = await ProjectProducts(_context.Products.AsNoTracking().Where(p => p.Barcode == barcode))
				.FirstOrDefaultAsync();

			if (product == null)
			{
				return NotFound(new { message = "Không tìm thấy sản phẩm có mã vạch này!" });
			}

			return Ok(product);
		}

		// 4. SEARCH: Tìm theo mã vạch/tên sản phẩm kết hợp lọc nhóm hàng (GET /api/products/search?keyword=...&categoryId=...)
		[HttpGet("search")]
		public async Task<IActionResult> Search([FromQuery] string? keyword, [FromQuery] int? categoryId)
		{
			var query = _context.Products.AsNoTracking().AsQueryable();

			if (!string.IsNullOrWhiteSpace(keyword))
			{
				query = query.Where(p => p.Barcode.Contains(keyword) || p.ProductName.Contains(keyword));
			}

			if (categoryId.HasValue)
			{
				query = query.Where(p => p.CategoryId == categoryId.Value);
			}

			var result = await ProjectProducts(query.OrderBy(p => p.ProductId)).ToListAsync();
			return Ok(result);
		}

		// 5. CREATE: Thêm mới sản phẩm (POST /api/products) — chỉ Admin và Warehouse
		[HttpPost]
		[Authorize(Roles = "Admin,Warehouse")]
		public async Task<IActionResult> Create([FromBody] Product newProduct)
		{
			if (!ModelState.IsValid)
			{
				return BadRequest(ModelState);
			}

			if (newProduct.Price < 0 || newProduct.StockQuantity < 0)
			{
				return BadRequest(new { message = "Đơn giá và số lượng tồn kho không được âm!" });
			}

			if (await _context.Products.AnyAsync(p => p.Barcode == newProduct.Barcode))
			{
				return Conflict(new { message = "Mã vạch này đã được sử dụng bởi sản phẩm khác!" });
			}

			if (!await _context.Categories.AnyAsync(c => c.CategoryId == newProduct.CategoryId))
			{
				return BadRequest(new { message = "Nhóm hàng được chọn không tồn tại!" });
			}

			_context.Products.Add(newProduct);
			await _context.SaveChangesAsync();

			return CreatedAtAction(nameof(GetById), new { id = newProduct.ProductId }, newProduct);
		}

		// 6. UPDATE: Cập nhật sản phẩm (PUT /api/products/{id}) — chỉ Admin và Warehouse
		[HttpPut("{id:int}")]
		[Authorize(Roles = "Admin,Warehouse")]
		public async Task<IActionResult> Update(int id, [FromBody] Product updateProduct)
		{
			if (!ModelState.IsValid)
			{
				return BadRequest(ModelState);
			}

			if (updateProduct.Price < 0 || updateProduct.StockQuantity < 0)
			{
				return BadRequest(new { message = "Đơn giá và số lượng tồn kho không được âm!" });
			}

			var product = await _context.Products.FindAsync(id);
			if (product == null)
			{
				return NotFound(new { message = "Không tìm thấy sản phẩm cần sửa!" });
			}

			if (await _context.Products.AnyAsync(p => p.ProductId != id && p.Barcode == updateProduct.Barcode))
			{
				return Conflict(new { message = "Mã vạch này đã được sử dụng bởi sản phẩm khác!" });
			}

			if (!await _context.Categories.AnyAsync(c => c.CategoryId == updateProduct.CategoryId))
			{
				return BadRequest(new { message = "Nhóm hàng được chọn không tồn tại!" });
			}

			product.Barcode = updateProduct.Barcode;
			product.ProductName = updateProduct.ProductName;
			product.Price = updateProduct.Price;
			product.StockQuantity = updateProduct.StockQuantity;
			product.CategoryId = updateProduct.CategoryId;
			await _context.SaveChangesAsync();

			return NoContent();
		}

		// 7. DELETE: Xóa sản phẩm (DELETE /api/products/{id}) — chỉ Admin và Warehouse
		[HttpDelete("{id:int}")]
		[Authorize(Roles = "Admin,Warehouse")]
		public async Task<IActionResult> Delete(int id)
		{
			var product = await _context.Products.FindAsync(id);
			if (product == null)
			{
				return NotFound(new { message = "Không tìm thấy sản phẩm cần xóa!" });
			}

			if (await _context.OrderDetails.AnyAsync(d => d.ProductId == id))
			{
				return Conflict(new { message = "Không thể xóa sản phẩm đã phát sinh trong hóa đơn!" });
			}

			_context.Products.Remove(product);
			await _context.SaveChangesAsync();

			return NoContent();
		}

		// Chiếu dữ liệu sản phẩm kèm tên nhóm hàng để Client hiển thị trực tiếp trên lưới
		private static IQueryable<ProductViewDto> ProjectProducts(IQueryable<Product> query)
		{
			return query.Select(p => new ProductViewDto
			{
				ProductId = p.ProductId,
				Barcode = p.Barcode,
				ProductName = p.ProductName,
				Price = p.Price,
				StockQuantity = p.StockQuantity,
				CategoryId = p.CategoryId,
				CategoryName = p.Category != null ? p.Category.CategoryName : string.Empty
			});
		}
	}

	public class ProductViewDto
	{
		public int ProductId { get; set; }
		public string Barcode { get; set; } = string.Empty;
		public string ProductName { get; set; } = string.Empty;
		public decimal Price { get; set; }
		public int StockQuantity { get; set; }
		public int CategoryId { get; set; }
		public string CategoryName { get; set; } = string.Empty;
	}
}
