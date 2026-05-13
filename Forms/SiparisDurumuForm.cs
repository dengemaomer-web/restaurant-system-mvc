using DevExpress.XtraEditors;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Views.Grid;
using RestaurantSystemMvc.Helpers;
using RestaurantSystemMvc.Models;
using RestaurantSystemMvc.Services;

namespace RestaurantSystemMvc.Forms;

public sealed class SiparisDurumuForm : BaseForm
{
    private readonly GridControl _grid = new();
    private readonly LabelControl _detail = Theme.Label("Sipariş seçiniz", 12, true);
    private List<Siparis> _orders = [];

    public SiparisDurumuForm() : base("Sipariş Durumu")
    {
        BuildLayout();
        LoadOrders();
    }

    private void BuildLayout()
    {
        var layout = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2 };
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 68));
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 32));
        var list = Theme.CardGroup("Aktif Siparişler") { Dock = DockStyle.Fill };
        var view = new GridView(_grid);
        _grid.MainView = view;
        _grid.Dock = DockStyle.Fill;
        Theme.StyleGrid(view);
        view.FocusedRowChanged += (_, _) => ShowSelected(view);
        list.Controls.Add(_grid);
        layout.Controls.Add(list, 0, 0);

        var detail = Theme.CardGroup("Detay ve Aksiyon") { Dock = DockStyle.Fill, Padding = new Padding(18) };
        _detail.Dock = DockStyle.Fill;
        var ready = Theme.Button("Hazır Olarak İşaretle", "✅") { Dock = DockStyle.Bottom };
        var delivered = Theme.Button("Teslim Edildi", "📦") { Dock = DockStyle.Bottom };
        ready.Click += (_, _) => ChangeStatus(SiparisDurumu.Hazir);
        delivered.Click += (_, _) => ChangeStatus(SiparisDurumu.TeslimEdildi);
        detail.Controls.Add(_detail);
        detail.Controls.Add(delivered);
        detail.Controls.Add(ready);
        layout.Controls.Add(detail, 1, 0);
        Body.Controls.Add(layout);
    }

    private void LoadOrders()
    {
        _orders = DataStore.Siparisler;
        _grid.DataSource = _orders.Select((o, i) => new { No = i + 1, o.MasaAdi, Durum = Badge(o.Durum), Toplam = o.Toplam.ToString("C2"), Saat = o.Tarih.ToString("HH:mm") }).ToList();
    }

    private static string Badge(SiparisDurumu status) => status switch
    {
        SiparisDurumu.Hazirlaniyor => "🟠 Hazırlanıyor",
        SiparisDurumu.Hazir => "🟢 Hazır",
        SiparisDurumu.TeslimEdildi => "⚪ Teslim Edildi",
        _ => status.ToString()
    };

    private void ShowSelected(GridView view)
    {
        int row = view.FocusedRowHandle;
        if (row < 0 || row >= _orders.Count) return;
        var order = _orders[row];
        _detail.Text = $"{order.MasaAdi}\n{Badge(order.Durum)}\n\n" + string.Join("\n", order.Kalemler.Select(k => $"{k.Adet} x {k.UrunAdi} - {k.Tutar:C2}")) + $"\n\nToplam: {order.Toplam:C2}";
    }

    private void ChangeStatus(SiparisDurumu status)
    {
        var view = (GridView)_grid.MainView;
        int row = view.FocusedRowHandle;
        if (row < 0 || row >= _orders.Count) return;
        _orders[row].Durum = status;
        DataStore.SaveSiparisler(_orders);
        LoadOrders();
    }
}
