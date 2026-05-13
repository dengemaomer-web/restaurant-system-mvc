using DevExpress.XtraEditors;
using RestaurantSystemMvc.Helpers;
using RestaurantSystemMvc.Models;
using RestaurantSystemMvc.Services;

namespace RestaurantSystemMvc.Forms;

public sealed class OdemeForm : BaseForm
{
    private readonly LookUpEdit _orders = new();
    private readonly RadioGroup _type = new();
    private readonly LabelControl _total = Theme.Label("₺0,00", 34, true);
    private List<Siparis> _data = [];

    public OdemeForm() : base("Ödeme")
    {
        BuildLayout();
        LoadOrders();
    }

    private void BuildLayout()
    {
        var card = Theme.CardGroup("Kasiyer Ödeme Ekranı") { Dock = DockStyle.Fill, Padding = new Padding(36) };
        _orders.Dock = DockStyle.Top;
        _orders.Height = 42;
        _orders.EditValueChanged += (_, _) => UpdateTotal();
        _type.Dock = DockStyle.Top;
        _type.Height = 78;
        _type.Properties.Items.Add(new DevExpress.XtraEditors.Controls.RadioGroupItem(OdemeTipi.Nakit, "💵 Nakit"));
        _type.Properties.Items.Add(new DevExpress.XtraEditors.Controls.RadioGroupItem(OdemeTipi.Kart, "💳 Kart"));
        _type.EditValue = OdemeTipi.Nakit;
        _total.ForeColor = ColorTranslator.FromHtml("#7ED957");
        _total.Dock = DockStyle.Top;
        _total.Height = 120;
        var complete = Theme.Button("Ödemeyi Tamamla", "✅") { Dock = DockStyle.Top, Height = 86 };
        complete.Click += (_, _) => CompletePayment();
        card.Controls.Add(complete);
        card.Controls.Add(_total);
        card.Controls.Add(_type);
        card.Controls.Add(_orders);
        Body.Controls.Add(card);
    }

    private void LoadOrders()
    {
        _data = DataStore.Siparisler.Where(o => o.Durum != SiparisDurumu.TeslimEdildi).ToList();
        _orders.Properties.DataSource = _data.Select(o => new { o.Id, Ad = $"{o.MasaAdi} - {o.Toplam:C2}" }).ToList();
        _orders.Properties.DisplayMember = "Ad";
        _orders.Properties.ValueMember = "Id";
    }

    private void UpdateTotal()
    {
        var order = _data.FirstOrDefault(o => o.Id.Equals(_orders.EditValue));
        _total.Text = order is null ? "₺0,00" : order.Toplam.ToString("C2");
    }

    private void CompletePayment()
    {
        var order = _data.FirstOrDefault(o => o.Id.Equals(_orders.EditValue));
        if (order is null) return;
        var payments = DataStore.Odemeler;
        payments.Add(new Odeme { SiparisId = order.Id, MasaAdi = order.MasaAdi, Tutar = order.Toplam, Tip = (OdemeTipi)_type.EditValue });
        var tables = DataStore.Masalar;
        var table = tables.FirstOrDefault(t => t.Id == order.MasaId);
        if (table is not null) table.Durum = MasaDurumu.Bos;
        var allOrders = DataStore.Siparisler;
        allOrders.RemoveAll(o => o.Id == order.Id);
        DataStore.SaveOdemeler(payments);
        DataStore.SaveMasalar(tables);
        DataStore.SaveSiparisler(allOrders);
        XtraMessageBox.Show("Ödeme başarıyla tamamlandı.", "POS");
        LoadOrders();
        UpdateTotal();
    }
}
