using DevExpress.XtraCharts;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Views.Grid;
using RestaurantSystemMvc.Helpers;
using RestaurantSystemMvc.Services;

namespace RestaurantSystemMvc.Forms;

public sealed class RaporlamaForm : BaseForm
{
    private readonly FlowLayoutPanel _kpis = new() { Dock = DockStyle.Top, Height = 112, FlowDirection = FlowDirection.LeftToRight };
    private readonly GridControl _grid = new();
    private readonly ChartControl _chart = new() { Dock = DockStyle.Fill };

    public RaporlamaForm() : base("Raporlama")
    {
        BuildLayout();
        LoadReports();
    }

    private void BuildLayout()
    {
        Body.Controls.Add(_kpis);
        var layout = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, Padding = new Padding(0, 10, 0, 0) };
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 58));
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 42));
        var gridCard = Theme.CardGroup("Ödeme Hareketleri") { Dock = DockStyle.Fill };
        var view = new GridView(_grid);
        _grid.MainView = view;
        _grid.Dock = DockStyle.Fill;
        Theme.StyleGrid(view);
        gridCard.Controls.Add(_grid);
        var chartCard = Theme.CardGroup("En Çok Satan Ürünler") { Dock = DockStyle.Fill };
        chartCard.Controls.Add(_chart);
        layout.Controls.Add(gridCard, 0, 0);
        layout.Controls.Add(chartCard, 1, 0);
        Body.Controls.Add(layout);
    }

    private void LoadReports()
    {
        var payments = DataStore.Odemeler;
        AddKpi("Günlük Ciro", payments.Where(p => p.Tarih.Date == DateTime.Today).Sum(p => p.Tutar).ToString("C2"));
        AddKpi("Aylık Ciro", payments.Where(p => p.Tarih.Month == DateTime.Today.Month && p.Tarih.Year == DateTime.Today.Year).Sum(p => p.Tutar).ToString("C2"));
        AddKpi("Kart Tahsilat", payments.Where(p => p.Tip.ToString() == "Kart").Sum(p => p.Tutar).ToString("C2"));
        AddKpi("Nakit Tahsilat", payments.Where(p => p.Tip.ToString() == "Nakit").Sum(p => p.Tutar).ToString("C2"));
        AddKpi("İşlem Sayısı", payments.Count.ToString());
        _grid.DataSource = payments.Select(p => new { p.MasaAdi, Tip = p.Tip.ToString(), Tutar = p.Tutar.ToString("C2"), Tarih = p.Tarih.ToString("dd.MM.yyyy HH:mm") }).ToList();

        var series = new Series("Satış", ViewType.Bar);
        foreach (var item in DataStore.Siparisler.SelectMany(o => o.Kalemler).GroupBy(k => k.UrunAdi).Select(g => new { Urun = g.Key, Adet = g.Sum(x => x.Adet) }).OrderByDescending(x => x.Adet).Take(8))
        {
            series.Points.Add(new SeriesPoint(item.Urun, item.Adet));
        }
        _chart.Series.Clear();
        _chart.Series.Add(series);
        _chart.BackColor = Theme.Card;
        _chart.ForeColor = Theme.Text;
    }

    private void AddKpi(string label, string value)
    {
        var card = new Panel { Width = 226, Height = 92, BackColor = Theme.Card, Margin = new Padding(7), Padding = new Padding(12) };
        card.Controls.Add(Theme.Label(value, 17, true) { Dock = DockStyle.Top, Height = 42 });
        card.Controls.Add(Theme.Label(label, 9) { Dock = DockStyle.Bottom, Height = 25, ForeColor = Theme.Muted });
        _kpis.Controls.Add(card);
    }
}
