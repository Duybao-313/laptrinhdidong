using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace MiniSuperMarketAPI.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreateDatabase : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Categories",
                columns: table => new
                {
                    CategoryId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CategoryName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Categories", x => x.CategoryId);
                });

            migrationBuilder.CreateTable(
                name: "Customers",
                columns: table => new
                {
                    CustomerId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CustomerName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    PhoneNumber = table.Column<string>(type: "nvarchar(15)", maxLength: 15, nullable: false),
                    Address = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    RewardPoints = table.Column<int>(type: "int", nullable: false),
                    MembershipRank = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Customers", x => x.CustomerId);
                });

            migrationBuilder.CreateTable(
                name: "Users",
                columns: table => new
                {
                    UserId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Username = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    PasswordHash = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: false),
                    FullName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Role = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Users", x => x.UserId);
                });

            migrationBuilder.CreateTable(
                name: "Products",
                columns: table => new
                {
                    ProductId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Barcode = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    ProductName = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    Price = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    StockQuantity = table.Column<int>(type: "int", nullable: false),
                    CategoryId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Products", x => x.ProductId);
                    table.ForeignKey(
                        name: "FK_Products_Categories_CategoryId",
                        column: x => x.CategoryId,
                        principalTable: "Categories",
                        principalColumn: "CategoryId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Orders",
                columns: table => new
                {
                    OrderId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    OrderCode = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    CustomerId = table.Column<int>(type: "int", nullable: false),
                    UserId = table.Column<int>(type: "int", nullable: false),
                    OrderDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    TotalAmount = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    PaymentMethod = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    Status = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Orders", x => x.OrderId);
                    table.ForeignKey(
                        name: "FK_Orders_Customers_CustomerId",
                        column: x => x.CustomerId,
                        principalTable: "Customers",
                        principalColumn: "CustomerId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Orders_Users_UserId",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "UserId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "OrderDetails",
                columns: table => new
                {
                    OrderDetailId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    OrderId = table.Column<int>(type: "int", nullable: false),
                    ProductId = table.Column<int>(type: "int", nullable: false),
                    Quantity = table.Column<int>(type: "int", nullable: false),
                    UnitPrice = table.Column<decimal>(type: "decimal(18,2)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_OrderDetails", x => x.OrderDetailId);
                    table.ForeignKey(
                        name: "FK_OrderDetails_Orders_OrderId",
                        column: x => x.OrderId,
                        principalTable: "Orders",
                        principalColumn: "OrderId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_OrderDetails_Products_ProductId",
                        column: x => x.ProductId,
                        principalTable: "Products",
                        principalColumn: "ProductId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "Categories",
                columns: new[] { "CategoryId", "CategoryName", "Description" },
                values: new object[,]
                {
                    { 1, "Bánh kẹo & Đồ ăn vặt", "Snack, bánh quy, kẹo dẻo" },
                    { 2, "Nước giải khát & Trà", "Nước ngọt, nước khoáng, trà" },
                    { 3, "Sữa & Sản phẩm từ sữa", "Sữa tươi, sữa chua, phô mai" },
                    { 4, "Mì gói & Thực phẩm ăn liền", "Mì ăn liền, phở khô, cháo gói" },
                    { 5, "Gia vị & Dầu ăn", "Nước mắm, hạt nêm, dầu thực vật" },
                    { 6, "Gạo & Ngũ cốc", "Gạo thơm, yến mạch, ngũ cốc ăn sáng" },
                    { 7, "Thực phẩm đông lạnh", "Chả giò, xúc xích, há cảo" },
                    { 8, "Trái cây & Rau củ", "Trái cây tươi, rau xanh đóng gói" },
                    { 9, "Thịt, cá & Hải sản", "Thịt heo, thịt bò, cá, tôm" },
                    { 10, "Bánh mì & Bánh ngọt", "Bánh mì sandwich, bánh kem, bánh ngọt" },
                    { 11, "Đồ dùng vệ sinh cá nhân", "Xà phòng, kem đánh răng, dầu gội" },
                    { 12, "Hóa phẩm & Tẩy rửa", "Nước giặt, nước lau sàn, nước rửa chén" },
                    { 13, "Văn phòng phẩm & Dụng cụ", "Bút, sổ, pin, đèn pin" },
                    { 14, "Đồ uống có cồn", "Bia, rượu, đồ uống lên men" },
                    { 15, "Hàng tiêu dùng khác", "Khẩu trang, túi bóng, nến" }
                });

            migrationBuilder.InsertData(
                table: "Customers",
                columns: new[] { "CustomerId", "Address", "CustomerName", "MembershipRank", "PhoneNumber", "RewardPoints" },
                values: new object[,]
                {
                    { 1, "Quận 1, TP. HCM", "Nguyễn Văn A", "Vàng", "0901122334", 150 },
                    { 2, "Quận 3, TP. HCM", "Trần Thị B", "Bạc", "0918877665", 50 },
                    { 3, "Quận Gò Vấp, TP. HCM", "Lê Văn C", "Chuẩn", "0983344556", 10 },
                    { 4, "Quận Bình Thạnh, TP. HCM", "Phạm Hồng Nhung", "Bạch Kim", "0988456789", 520 },
                    { 5, "Quận Phú Nhuận, TP. HCM", "Võ Thành Nam", "Bạc", "0909567890", 80 },
                    { 6, "Quận 7, TP. HCM", "Đặng Minh Khôi", "Chuẩn", "0903344557", 30 },
                    { 7, "Quận 10, TP. HCM", "Bùi Thị Lan", "Vàng", "0912233445", 210 },
                    { 8, "TP. Thủ Đức, TP. HCM", "Hồ Quang Huy", "Bạc", "0938776655", 95 },
                    { 9, "Quận 5, TP. HCM", "Ngô Thanh Trúc", "Bạch Kim", "0977112233", 600 },
                    { 10, "Quận Tân Bình, TP. HCM", "Đỗ Văn Tài", "Chuẩn", "0968554433", 15 },
                    { 11, "Quận 6, TP. HCM", "Trịnh Thị Mai", "Vàng", "0934112233", 180 },
                    { 12, "Quận 8, TP. HCM", "Lý Hoàng Long", "Bạc", "0945223366", 65 },
                    { 13, "Quận 12, TP. HCM", "Phan Thị Kim Ngân", "Chuẩn", "0956334477", 0 },
                    { 14, "Huyện Bình Chánh, TP. HCM", "Cao Văn Phúc", "Vàng", "0907665544", 320 },
                    { 15, "Huyện Nhà Bè, TP. HCM", "Mai Thị Thu Hà", "Bạc", "0919887766", 110 }
                });

            migrationBuilder.InsertData(
                table: "Users",
                columns: new[] { "UserId", "FullName", "IsActive", "PasswordHash", "Role", "Username" },
                values: new object[,]
                {
                    { 1, "Quản trị viên hệ thống", true, "8d969eef6ecad3c29a3a629280e686cf0c3f5d5a86aff3ca12020c923adc6c92", "Admin", "admin" },
                    { 2, "Nguyễn Thị Thu Ngân", true, "8d969eef6ecad3c29a3a629280e686cf0c3f5d5a86aff3ca12020c923adc6c92", "Cashier", "cashier" },
                    { 3, "Trần Văn Hùng", true, "8d969eef6ecad3c29a3a629280e686cf0c3f5d5a86aff3ca12020c923adc6c92", "Cashier", "cashier02" },
                    { 4, "Lê Thị Hoa", true, "8d969eef6ecad3c29a3a629280e686cf0c3f5d5a86aff3ca12020c923adc6c92", "Cashier", "cashier03" },
                    { 5, "Phạm Văn Dũng", true, "8d969eef6ecad3c29a3a629280e686cf0c3f5d5a86aff3ca12020c923adc6c92", "Cashier", "cashier04" },
                    { 6, "Nguyễn Hoàng Anh", true, "8d969eef6ecad3c29a3a629280e686cf0c3f5d5a86aff3ca12020c923adc6c92", "Admin", "manager01" },
                    { 7, "Võ Thị Bích", true, "8d969eef6ecad3c29a3a629280e686cf0c3f5d5a86aff3ca12020c923adc6c92", "Cashier", "cashier05" },
                    { 8, "Đặng Quốc Bảo", true, "8d969eef6ecad3c29a3a629280e686cf0c3f5d5a86aff3ca12020c923adc6c92", "Cashier", "cashier06" },
                    { 9, "Bùi Minh Tuấn", true, "8d969eef6ecad3c29a3a629280e686cf0c3f5d5a86aff3ca12020c923adc6c92", "Cashier", "cashier07" },
                    { 10, "Hồ Thị Ánh", true, "8d969eef6ecad3c29a3a629280e686cf0c3f5d5a86aff3ca12020c923adc6c92", "Cashier", "cashier08" },
                    { 11, "Ngô Văn Kiệt", true, "8d969eef6ecad3c29a3a629280e686cf0c3f5d5a86aff3ca12020c923adc6c92", "Cashier", "cashier09" },
                    { 12, "Đỗ Thị Hằng", true, "8d969eef6ecad3c29a3a629280e686cf0c3f5d5a86aff3ca12020c923adc6c92", "Cashier", "cashier10" },
                    { 13, "Trịnh Đức Thắng", true, "8d969eef6ecad3c29a3a629280e686cf0c3f5d5a86aff3ca12020c923adc6c92", "Admin", "manager02" },
                    { 14, "Lý Thị Ngọc", true, "8d969eef6ecad3c29a3a629280e686cf0c3f5d5a86aff3ca12020c923adc6c92", "Cashier", "cashier11" },
                    { 15, "Phan Văn Lộc", false, "8d969eef6ecad3c29a3a629280e686cf0c3f5d5a86aff3ca12020c923adc6c92", "Cashier", "cashier12" }
                });

            migrationBuilder.InsertData(
                table: "Orders",
                columns: new[] { "OrderId", "CustomerId", "OrderCode", "OrderDate", "PaymentMethod", "Status", "TotalAmount", "UserId" },
                values: new object[,]
                {
                    { 1, 1, "HD0001", new DateTime(2026, 11, 1, 9, 15, 0, 0, DateTimeKind.Unspecified), "Tiền mặt", "Hoàn thành", 56000m, 2 },
                    { 2, 2, "HD0002", new DateTime(2026, 11, 2, 10, 5, 0, 0, DateTimeKind.Unspecified), "Chuyển khoản", "Hoàn thành", 31500m, 3 },
                    { 3, 3, "HD0003", new DateTime(2026, 11, 3, 14, 20, 0, 0, DateTimeKind.Unspecified), "Tiền mặt", "Hoàn thành", 32000m, 4 },
                    { 4, 4, "HD0004", new DateTime(2026, 11, 4, 8, 45, 0, 0, DateTimeKind.Unspecified), "Thẻ ngân hàng", "Hoàn thành", 22500m, 5 },
                    { 5, 5, "HD0005", new DateTime(2026, 11, 5, 16, 30, 0, 0, DateTimeKind.Unspecified), "Tiền mặt", "Hoàn thành", 60000m, 7 },
                    { 6, 6, "HD0006", new DateTime(2026, 11, 6, 11, 10, 0, 0, DateTimeKind.Unspecified), "Chuyển khoản", "Hoàn thành", 190000m, 8 },
                    { 7, 7, "HD0007", new DateTime(2026, 11, 7, 9, 50, 0, 0, DateTimeKind.Unspecified), "Tiền mặt", "Hoàn thành", 60000m, 9 },
                    { 8, 8, "HD0008", new DateTime(2026, 11, 8, 15, 25, 0, 0, DateTimeKind.Unspecified), "Thẻ ngân hàng", "Hoàn thành", 24000m, 10 },
                    { 9, 9, "HD0009", new DateTime(2026, 11, 9, 10, 40, 0, 0, DateTimeKind.Unspecified), "Tiền mặt", "Hoàn thành", 50000m, 11 },
                    { 10, 10, "HD0010", new DateTime(2026, 11, 10, 13, 15, 0, 0, DateTimeKind.Unspecified), "Chuyển khoản", "Hoàn thành", 21000m, 12 },
                    { 11, 11, "HD0011", new DateTime(2026, 11, 11, 17, 5, 0, 0, DateTimeKind.Unspecified), "Tiền mặt", "Hoàn thành", 45000m, 14 },
                    { 12, 12, "HD0012", new DateTime(2026, 11, 12, 8, 30, 0, 0, DateTimeKind.Unspecified), "Thẻ ngân hàng", "Hoàn thành", 130000m, 15 },
                    { 13, 13, "HD0013", new DateTime(2026, 11, 13, 12, 45, 0, 0, DateTimeKind.Unspecified), "Tiền mặt", "Đang xử lý", 62000m, 2 },
                    { 14, 14, "HD0014", new DateTime(2026, 11, 14, 18, 20, 0, 0, DateTimeKind.Unspecified), "Chuyển khoản", "Hoàn thành", 116000m, 3 },
                    { 15, 15, "HD0015", new DateTime(2026, 11, 15, 9, 5, 0, 0, DateTimeKind.Unspecified), "Tiền mặt", "Đã hủy", 145000m, 4 }
                });

            migrationBuilder.InsertData(
                table: "Products",
                columns: new[] { "ProductId", "Barcode", "CategoryId", "Price", "ProductName", "StockQuantity" },
                values: new object[,]
                {
                    { 1, "8934563130021", 1, 28000m, "Bánh quy bơ Cosy 300g", 120 },
                    { 2, "8934563130038", 1, 15000m, "Kẹo dẻo hương trái cây 150g", 200 },
                    { 3, "8935001201019", 2, 10500m, "Nước ngọt Coca-Cola lon 330ml", 300 },
                    { 4, "8935001201026", 2, 12000m, "Trà xanh Không Độ chai 500ml", 250 },
                    { 5, "8934673120015", 3, 32000m, "Sữa tươi Vinamilk có đường 1L", 90 },
                    { 6, "8934673120022", 3, 25000m, "Sữa chua Vinamilk lốc 4 hộp", 80 },
                    { 7, "8934567890123", 4, 4500m, "Mì Hảo Hảo tôm chua cay", 500 },
                    { 8, "8934567890130", 4, 7000m, "Phở bò Vifon gói 65g", 200 },
                    { 9, "8934826110017", 5, 30000m, "Nước mắm Nam Ngư 500ml", 60 },
                    { 10, "8934826110024", 5, 45000m, "Dầu ăn Tường An 1L", 70 },
                    { 11, "8934974120013", 6, 190000m, "Gạo ST25 túi 5kg", 40 },
                    { 12, "8934974120020", 6, 65000m, "Yến mạch Quaker 500g", 35 },
                    { 13, "8935048210011", 7, 62000m, "Xúc xích Vissan 500g", 55 },
                    { 14, "8935048210028", 7, 58000m, "Há cảo tôm đông lạnh 500g", 30 },
                    { 15, "8935123450014", 12, 145000m, "Nước giặt Omo 3kg", 45 }
                });

            migrationBuilder.InsertData(
                table: "OrderDetails",
                columns: new[] { "OrderDetailId", "OrderId", "ProductId", "Quantity", "UnitPrice" },
                values: new object[,]
                {
                    { 1, 1, 1, 2, 28000m },
                    { 2, 2, 3, 3, 10500m },
                    { 3, 3, 5, 1, 32000m },
                    { 4, 4, 7, 5, 4500m },
                    { 5, 5, 9, 2, 30000m },
                    { 6, 6, 11, 1, 190000m },
                    { 7, 7, 2, 4, 15000m },
                    { 8, 8, 4, 2, 12000m },
                    { 9, 9, 6, 2, 25000m },
                    { 10, 10, 8, 3, 7000m },
                    { 11, 11, 10, 1, 45000m },
                    { 12, 12, 12, 2, 65000m },
                    { 13, 13, 13, 1, 62000m },
                    { 14, 14, 14, 2, 58000m },
                    { 15, 15, 15, 1, 145000m }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Customers_PhoneNumber",
                table: "Customers",
                column: "PhoneNumber",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_OrderDetails_OrderId",
                table: "OrderDetails",
                column: "OrderId");

            migrationBuilder.CreateIndex(
                name: "IX_OrderDetails_ProductId",
                table: "OrderDetails",
                column: "ProductId");

            migrationBuilder.CreateIndex(
                name: "IX_Orders_CustomerId",
                table: "Orders",
                column: "CustomerId");

            migrationBuilder.CreateIndex(
                name: "IX_Orders_OrderCode",
                table: "Orders",
                column: "OrderCode",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Orders_UserId",
                table: "Orders",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_Products_Barcode",
                table: "Products",
                column: "Barcode",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Products_CategoryId",
                table: "Products",
                column: "CategoryId");

            migrationBuilder.CreateIndex(
                name: "IX_Users_Username",
                table: "Users",
                column: "Username",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "OrderDetails");

            migrationBuilder.DropTable(
                name: "Orders");

            migrationBuilder.DropTable(
                name: "Products");

            migrationBuilder.DropTable(
                name: "Customers");

            migrationBuilder.DropTable(
                name: "Users");

            migrationBuilder.DropTable(
                name: "Categories");
        }
    }
}
