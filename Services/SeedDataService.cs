using RestaurantSystemMvc.Models;

namespace RestaurantSystemMvc.Services;

public static class SeedDataService
{
    public static void EnsureSeedData()
    {
        if (DataStore.Masalar.Count == 0)
        {
            DataStore.SaveMasalar(Enumerable.Range(1, 18).Select(i => new Masa
            {
                Ad = $"Masa {i:00}",
                Kapasite = i % 3 == 0 ? 6 : 4,
                Durum = i switch { 2 or 7 or 11 => MasaDurumu.Dolu, 5 or 13 => MasaDurumu.Rezerve, _ => MasaDurumu.Bos }
            }));
        }

        if (DataStore.Menuler.Count == 0)
        {
            DataStore.SaveMenuler(new[]
            {
                new MenuUrunu { Ad = "Mercimek Çorbası", Kategori = "Çorbalar", Fiyat = 95, Ikon = "🥣" },
                new MenuUrunu { Ad = "Izgara Köfte", Kategori = "Ana Yemek", Fiyat = 320, Ikon = "🍖" },
                new MenuUrunu { Ad = "Tavuk Şiş", Kategori = "Ana Yemek", Fiyat = 285, Ikon = "🍗" },
                new MenuUrunu { Ad = "Sezar Salata", Kategori = "Salatalar", Fiyat = 210, Ikon = "🥗" },
                new MenuUrunu { Ad = "Lahmacun", Kategori = "Fırın", Fiyat = 120, Ikon = "🍕" },
                new MenuUrunu { Ad = "Künefe", Kategori = "Tatlılar", Fiyat = 175, Ikon = "🍮" },
                new MenuUrunu { Ad = "Türk Kahvesi", Kategori = "İçecekler", Fiyat = 70, Ikon = "☕" },
                new MenuUrunu { Ad = "Limonata", Kategori = "İçecekler", Fiyat = 85, Ikon = "🍋" }
            });
        }
    }
}
