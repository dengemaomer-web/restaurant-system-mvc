using DevExpress.XtraEditors;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Views.Grid;
using RestaurantSystemMvc.Helpers;
using RestaurantSystemMvc.Models;
using RestaurantSystemMvc.Services;

namespace RestaurantSystemMvc.Forms;

public sealed class MenuYonetimiForm : BaseForm
{
    private readonly GridControl _grid = new();
    private readonly TextEdit _search = new() { Properties = { NullValuePrompt = "Ürün ara..." } };
    private readonly ComboBoxEdit _category = new();
    private List<MenuUrunu> _data = [];

    public MenuYonetimiForm() : base("Menü Yönetimi")
    {
        BuildLayout();
        LoadMenu();
    }

    private void BuildLayout()
    {
        var card = Theme.CardGroup("Ürün Listesi") { Dock = DockStyle.Fill };
        var filters = new FlowLayoutPanel { Dock = DockStyle.Top, Height = 58, Padding = new Padding(8) };
        _search.Width = 310;
        _category.Width = 220;
        _search.EditValueChanged += (_, _) => ApplyFilter();
        _category.SelectedIndexChanged += (_, _) => ApplyFilter();
        filters.Controls.Add(_search);
        filters.Controls.Add(_category);
        card.Controls.Add(_grid);
        card.Controls.Add(filters);
        var view = new GridView(_grid);
        _grid.MainView = view;
        _grid.Dock = DockStyle.Fill;
        Theme.StyleGrid(view);
        Body.Controls.Add(card);
    }

    private void LoadMenu()
    {
        _data = DataStore.Menuler;
        _category.Properties.Items.Clear();
        _category.Properties.Items.Add("Tümü");
        _category.Properties.Items.AddRange(_data.Select(m => m.Kategori).Distinct().OrderBy(x => x).ToArray());
        _category.SelectedIndex = 0;
        ApplyFilter();
    }

    private void ApplyFilter()
    {
        var query = _data.AsEnumerable();
        if (!string.IsNullOrWhiteSpace(_search.Text)) query = query.Where(x => x.Ad.Contains(_search.Text, StringComparison.CurrentCultureIgnoreCase));
        if (_category.Text != "Tümü" && !string.IsNullOrWhiteSpace(_category.Text)) query = query.Where(x => x.Kategori == _category.Text);
        _grid.DataSource = query.Select(x => new { x.Ikon, Ürün = x.Ad, x.Kategori, Fiyat = x.Fiyat.ToString("C2"), Aktif = x.Aktif ? "🟢 Aktif" : "🔴 Pasif" }).ToList();
    }
}
