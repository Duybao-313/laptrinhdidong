namespace MiniSupermarket.WinForms
{
	internal static class Program
	{
		/// <summary>
		/// Điểm khởi chạy của ứng dụng WinForms Client.
		/// </summary>
		[STAThread]
		static void Main()
		{
			ApplicationConfiguration.Initialize();

			// Màn hình đăng nhập luôn hiện ra đầu tiên, sau khi đăng nhập mới mở Form quản lý
			Application.Run(new FormLogin());
		}
	}
}
