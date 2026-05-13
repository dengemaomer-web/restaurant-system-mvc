using DevExpress.XtraEditors;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Views.Grid;
using RestaurantSystemMvc.Helpers;
using RestaurantSystemMvc.Models;
using RestaurantSystemMvc.Services;

namespace RestaurantSystemMvc.Forms;

public sealed class SiparisAlmaForm : BaseForm
{
    private readonly FlowLayoutPanel _products = new() { Dock = DockStyle.Fill, AutoScroll = true, Padding = new Padding(8) };
    private readonly FlowLayoutPanel _categories = new() { Dock = DockStyle.Top, Height = 62, Padding = new Padding(8) };
    private readonly LookUpEdit _table = new();
    private readonly SpinEdit _quantity = new() { Value = 1, Properties = { MinValue = 1, MaxValue = 99 } };
    private readonly GridControl _cartGrid = new();
    private readonly LabelControl _total = Theme.Label("₺0,00", 28, true);
    private readonly List<SiparisKalemi> _cart = [];
    private List<MenuUrunu> _menu = [];
    private MenuUrunu? _selectedProduct;

    public SiparisAlmaForm() : base("Sipariş Alma")
    {
        BuildLayout();
        LoadData();
    }

    private void BuildLayout()
    {
        var layout = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 3 };
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 42));
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 24));
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 34));

        var productCard = Theme.CardGroup("Ürünler") { Dock = DockStyle.Fill };
        productCard.Controls.Add(_products);
        productCard.Controls.Add(_categories);
        layout.Controls.Add(productCard, 0, 0);

        var actionCard = Theme.CardGroup("Sipariş Detayı") { Dock = DockStyle.Fill, Padding = new Padding(18) };
        _table.Dock = DockStyle.Top;
        _quantity.Dock = DockStyle.Top;
        var selected = Theme.Label("Ürün seçiniz", 16, true) { Dock = DockStyle.Top, Height = 70 };
        var add = Theme.Button("Sepete Ekle", "➕") { Dock = DockStyle.Top, Height = 72 };
        add.Click += (_, _) => AddToCart(selected);
        actionCard.Controls.Add(add);
        actionCard.Controls.Add(_quantity);
        actionCard.Controls.Add(selected);
        actionCard.Controls.Add(_table);
        layout.Controls.Add(actionCard, 1, 0);

        var cartCard = Theme.CardGroup("Sepet") { Dock = DockStyle.Fill };
        var view = new GridView(_cartGrid);
        _cartGrid.MainView = view;
        _cartGrid.Dock = DockStyle.Fill;
        Theme.StyleGrid(view);
        _total.Dock = DockStyle.Bottom;
        _total.Height = 76;
        _total.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far;
        var save = Theme.Button("Siparişi Gönder", "🧾") { Dock = DockStyle.Bottom, Height = 68 };
        save.Click += (_, _) => SaveOrder();
        cartCard.Controls.Add(_cartGrid);
        cartCard.Controls.Add(save);
        cartCard.Controls.Add(_total);
        layout.Controls.Add(cartCard, 2, 0);
        Body.Controls.Add(layout);

        void select(MenuUrunu product)
        {
            _selectedProduct = product;
            selected.Text = $"{product.Ikon} {product.Ad}\n{product.Fiyat:C2}";
        }
        Tag = (Action<MenuUrunu>)select;
    }

    private void LoadData()
    {
        _menu = DataStore.Menuler.Where(x => x.Aktif).ToList();
        _table.Properties.DataSource = DataStore.Masalar.Where(m => m.Durum != MasaDurumu.Rezerve).ToList();
        _table.Properties.DisplayMember = "Ad";
        _table.Properties.ValueMember = "Id";
        foreach (var category in new[] { "Tümü" }.Concat(_menu.Select(x => x.Kategori).Distinct()))
        {
            var button = Theme.Button(category, "") { Width = 135, Height = 44, Margin = new Padding(4) };
            button.Click += (_, _) => RenderProducts(category);
            _categories.Controls.Add(button);
        }
        RenderProducts("Tümü");
        RefreshCart();
    }

    private void RenderProducts(string category)
    {
        _products.Controls.Clear();
        foreach (var item in _menu.Where(x => category == "Tümü" || x.Kategori == category))
        {
            var button = Theme.Button($"{item.Ad}\n{item.Fiyat:C2}", item.Ikon) { Width = 180, Height = 96, Margin = new Padding(8) };
            button.Click += (_, _) => ((Action<MenuUrunu>)Tag!)(item);
            _products.Controls.Add(button);
        }
    }

    private void AddToCart(LabelControl selected)
    {
        if (_selectedProduct is null) return;
        var existing = _cart.FirstOrDefault(x => x.UrunId == _selectedProduct.Id);
        if (existing is null) _cart.Add(new SiparisKalemi { UrunId = _selectedProduct.Id, UrunAdi = _selectedProduct.Ad, BirimFiyat = _selectedProduct.Fiyat, Adet = Convert.ToInt32(_quantity.Value) });
        else existing.Adet += Convert.ToInt32(_quantity.Value);
        selected.Text = "Ürün sepete eklendi";
        RefreshCart();
    }

    private void RefreshCart()
    {
        _cartGrid.DataSource = _cart.Select(x => new { Ürün = x.UrunAdi, x.Adet, Fiyat = x.BirimFiyat.ToString("C2"), Tutar = x.Tutar.ToString("C2") }).ToList();
        _total.Text = $"TOPLAM  {_cart.Sum(x => x.Tutar):C2}";
    }

    private void SaveOrder()
    {
        if (_table.EditValue is not Guid tableId || _cart.Count == 0) return;
        var tables = DataStore.Masalar;
        var table = tables.First(m => m.Id == tableId);
        table.Durum = MasaDurumu.Dolu;
        var orders = DataStore.Siparisler;
        orders.Add(new Siparis { MasaId = table.Id, MasaAdi = table.Ad, Kalemler = _cart.ToList() });
        DataStore.SaveMasalar(tables);
        DataStore.SaveSiparisler(orders);
        XtraMessageBox.Show("Sipariş mutfağa gönderildi.", "Başarılı");
        Close();
    }
}
