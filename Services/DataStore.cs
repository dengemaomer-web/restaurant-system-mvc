using RestaurantSystemMvc.Models;

namespace RestaurantSystemMvc.Services;

public static class DataStore
{
    private const string TablesFile = "masalar.json";
    private const string MenuFile = "menuler.json";
    private const string OrdersFile = "siparisler.json";
    private const string PaymentsFile = "odemeler.json";

    public static List<Masa> Masalar => JsonService.Load<Masa>(TablesFile);
    public static List<MenuUrunu> Menuler => JsonService.Load<MenuUrunu>(MenuFile);
    public static List<Siparis> Siparisler => JsonService.Load<Siparis>(OrdersFile);
    public static List<Odeme> Odemeler => JsonService.Load<Odeme>(PaymentsFile);

    public static void SaveMasalar(IEnumerable<Masa> data) => JsonService.Save(TablesFile, data);
    public static void SaveMenuler(IEnumerable<MenuUrunu> data) => JsonService.Save(MenuFile, data);
    public static void SaveSiparisler(IEnumerable<Siparis> data) => JsonService.Save(OrdersFile, data);
    public static void SaveOdemeler(IEnumerable<Odeme> data) => JsonService.Save(PaymentsFile, data);
}
