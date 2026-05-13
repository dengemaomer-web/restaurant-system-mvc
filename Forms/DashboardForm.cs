using DevExpress.XtraEditors;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Views.Grid;
using RestaurantSystemMvc.Helpers;
using RestaurantSystemMvc.Models;
using RestaurantSystemMvc.Services;

namespace RestaurantSystemMvc.Forms;

public sealed class DashboardForm : BaseForm
{
    private readonly GridControl _readyGrid = new();
    private readonly GridControl _allGrid = new();
    private readonly FlowLayoutPanel _kpiPanel = new() { Dock = DockStyle.Top, Height = 118, FlowDirection = FlowDirection.LeftToRight };

    public DashboardForm() : base("Restaurant Yönetim Paneli")
    {
        BuildLayout();
        LoadData();
    }

    private void BuildLayout()
    {
        var title = Theme.Label("Restaurant Yönetim Paneli", 22, true);
        title.Dock = DockStyle.Top;
        title.Height = 44;
        Body.Controls.Add(title);
        Body.Controls.Add(_kpiPanel);

        var buttons = new FlowLayoutPanel { Dock = DockStyle.Bottom, Height = 92, FlowDirection = FlowDirection.LeftToRight, Padding = new Padding(0, 14, 0, 0) };
        AddNavButton(buttons, "Masa Yönetimi", "🪑", () => new MasaYonetimiForm().ShowDialog(this));
        AddNavButton(buttons, "Menü Yönetimi", "🍔", () => new MenuYonetimiForm().ShowDialog(this));
        AddNavButton(buttons, "Sipariş Al", "🧾", () => new SiparisAlmaForm().ShowDialog(this));
        AddNavButton(buttons, "Sipariş Durumu", "🔄", () => new SiparisDurumuForm().ShowDialog(this));
        AddNavButton(buttons, "Ödeme", "💳", () => new OdemeForm().ShowDialog(this));
        AddNavButton(buttons, "Raporlar", "📊", () => new RaporlamaForm().ShowDialog(this));
        Body.Controls.Add(buttons);

        var grids = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 1, Padding = new Padding(0, 10, 0, 0) };
        grids.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
        grids.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
        grids.Controls.Add(GridCard("Hazır Siparişler", _readyGrid), 0, 0);
        grids.Controls.Add(GridCard("Tüm Siparişler", _allGrid), 1, 0);
        Body.Controls.Add(grids);
    }

    private static Control GridCard(string title, GridControl grid)
    {
        var card = Theme.CardGroup(title) { Dock = DockStyle.Fill, Margin = new Padding(6) };
        var view = new GridView(grid);
        grid.MainView = view;
        grid.Dock = DockStyle.Fill;
        grid.BackColor = Theme.Card;
        Theme.StyleGrid(view);
        card.Controls.Add(grid);
        return card;
    }

    private static void AddNavButton(FlowLayoutPanel panel, string text, string icon, Action action)
    {
        var button = Theme.Button(text, icon) { Width = 190, Margin = new Padding(8) };
        button.Click += (_, _) => action();
        panel.Controls.Add(button);
    }

    private void LoadData()
    {
        var orders = DataStore.Siparisler;
        _readyGrid.DataSource = orders.Where(o => o.Durum == SiparisDurumu.Hazir).Select(OrderRow).ToList();
        _allGrid.DataSource = orders.Select(OrderRow).ToList();
        _kpiPanel.Controls.Clear();
        AddKpi("Aktif Masa", DataStore.Masalar.Count(m => m.Durum == MasaDurumu.Dolu).ToString(), "🪑");
        AddKpi("Günlük Ciro", DataStore.Odemeler.Where(o => o.Tarih.Date == DateTime.Today).Sum(o => o.Tutar).ToString("C2"), "₺");
        AddKpi("Bekleyen Sipariş", orders.Count(o => o.Durum == SiparisDurumu.Hazirlaniyor).ToString(), "⏳");
        AddKpi("Hazır Sipariş", orders.Count(o => o.Durum == SiparisDurumu.Hazir).ToString(), "✅");
    }

    private void AddKpi(string name, string value, string icon)
    {
        var card = new Panel { Width = 290, Height = 95, BackColor = Theme.Card, Margin = new Padding(8), Padding = new Padding(14) };
        card.Controls.Add(Theme.Label($"{icon}  {value}", 21, true) { Dock = DockStyle.Top, Height = 42 });
        card.Controls.Add(Theme.Label(name, 10) { Dock = DockStyle.Bottom, Height = 28, ForeColor = Theme.Muted });
        _kpiPanel.Controls.Add(card);
    }

    private static object OrderRow(Siparis o) => new { o.MasaAdi, Durum = o.Durum.ToString(), Toplam = o.Toplam.ToString("C2"), Saat = o.Tarih.ToString("HH:mm") };
}
