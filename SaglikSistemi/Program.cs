using SaglikSistemiSinifYapisi;

namespace SaglikSistemi
{
    internal static class Program
    {
        /// <summary>
        ///  The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            // To customize application configuration such as set high DPI settings or default font,
            // see https://aka.ms/applicationconfiguration.
            ApplicationConfiguration.Initialize();
            // WinForms projesi hem Class Library'yi hem kendi formlarını gördüğü için ikisini burada bağlıyoruz
            Uye.PanelAcmaAksiyonu = (uye) => new FrmUyePaneli(uye).Show();
            //TODO aşağıdakini formu oluşturunca aç
            //Admin.PanelAcmaAksiyonu = (admin) => new FrmAdminPaneli(admin).Show();
            Application.Run(new FrmGiris());
        }
    }
}