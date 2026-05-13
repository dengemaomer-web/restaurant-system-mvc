using DevExpress.LookAndFeel;
using DevExpress.Skins;
using DevExpress.UserSkins;
using RestaurantSystemMvc.Forms;
using RestaurantSystemMvc.Services;

namespace RestaurantSystemMvc;

internal static class Program
{
    /// <summary>
    /// Uygulamanın ana giriş noktası; DevExpress koyu tema ve örnek veriler burada hazırlanır.
    /// </summary>
    [STAThread]
    private static void Main()
    {
        ApplicationConfiguration.Initialize();
        BonusSkins.Register();
        SkinManager.EnableFormSkins();
        UserLookAndFeel.Default.SetSkinStyle(SkinStyle.Office2019Black);

        SeedDataService.EnsureSeedData();
        Application.Run(new DashboardForm());
    }
}
