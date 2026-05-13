namespace RestaurantSystemMvc.Models;

public enum MasaDurumu { Bos, Dolu, Rezerve }
public enum SiparisDurumu { Hazirlaniyor, Hazir, TeslimEdildi }
public enum OdemeTipi { Nakit, Kart }

public sealed class Masa
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string Ad { get; set; } = string.Empty;
    public int Kapasite { get; set; }
    public MasaDurumu Durum { get; set; }
}

public sealed class MenuUrunu
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string Ad { get; set; } = string.Empty;
    public string Kategori { get; set; } = string.Empty;
    public decimal Fiyat { get; set; }
    public bool Aktif { get; set; } = true;
    public string Ikon { get; set; } = "🍽️";
}

public sealed class SiparisKalemi
{
    public Guid UrunId { get; set; }
    public string UrunAdi { get; set; } = string.Empty;
    public int Adet { get; set; }
    public decimal BirimFiyat { get; set; }
    public decimal Tutar => Adet * BirimFiyat;
}

public sealed class Siparis
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid MasaId { get; set; }
    public string MasaAdi { get; set; } = string.Empty;
    public DateTime Tarih { get; set; } = DateTime.Now;
    public SiparisDurumu Durum { get; set; } = SiparisDurumu.Hazirlaniyor;
    public List<SiparisKalemi> Kalemler { get; set; } = [];
    public decimal Toplam => Kalemler.Sum(k => k.Tutar);
}

public sealed class Odeme
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid SiparisId { get; set; }
    public string MasaAdi { get; set; } = string.Empty;
    public DateTime Tarih { get; set; } = DateTime.Now;
    public OdemeTipi Tip { get; set; }
    public decimal Tutar { get; set; }
}
