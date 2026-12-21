namespace THCoffee.BanHang;

static class Program
{
    [STAThread]
    static void Main()
    {
        ApplicationConfiguration.Initialize();
        Application.Run(new FrmBanHang());
    }
}
