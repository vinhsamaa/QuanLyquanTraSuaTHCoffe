namespace THCoffeeApp;

static class Program
{
    [STAThread]
    static void Main()
    {
        ApplicationConfiguration.Initialize();
        try
        {
            Db.Query("SELECT 1");   // kiểm tra kết nối ngay khi mở app
        }
        catch (Exception ex)
        {
            MessageBox.Show("Không kết nối được SQL Server:\n" + ex.Message +
                "\n\nSửa chuỗi kết nối trong Db.cs hoặc đặt biến môi trường THCOFFEE_CONN.",
                "TH Coffee", MessageBoxButtons.OK, MessageBoxIcon.Error);
            return;
        }
        Application.Run(new MainForm());
    }
}
