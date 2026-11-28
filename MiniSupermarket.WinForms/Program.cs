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
			Application.Run(new FormCategoryManagement());
		}
	}
}
