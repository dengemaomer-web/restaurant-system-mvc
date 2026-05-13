using DevExpress.XtraEditors;
using RestaurantSystemMvc.Helpers;
using RestaurantSystemMvc.Models;
using RestaurantSystemMvc.Services;

namespace RestaurantSystemMvc.Forms;

public sealed class MasaYonetimiForm : BaseForm
{
    private readonly FlowLayoutPanel _tables = new() { Dock = DockStyle.Fill, AutoScroll = true, Padding = new Padding(8) };
    private readonly ComboBoxEdit _status = new();
    private readonly TextEdit _name = new();
    private readonly SpinEdit _capacity = new();
    private List<Masa> _data = [];
    private Masa? _selected;

    public MasaYonetimiForm() : base("Masa Yönetimi")
    {
        BuildLayout();
        LoadTables();
    }

    private void BuildLayout()
    {
        var layout = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2 };
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 72));
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 28));
        layout.Controls.Add(Theme.CardGroup("Salon Masa Planı") { Dock = DockStyle.Fill, Controls = { _tables } }, 0, 0);

        var edit = Theme.CardGroup("Masa Detayı") { Dock = DockStyle.Fill, Padding = new Padding(20) };
        edit.Controls.Add(Stacked("Durum", _status, 185));
        edit.Controls.Add(Stacked("Kapasite", _capacity, 120));
        edit.Controls.Add(Stacked("Masa Adı", _name, 55));
        var save = Theme.Button("Kaydet", "💾") { Dock = DockStyle.Bottom };
        save.Click += (_, _) => SaveSelected();
        edit.Controls.Add(save);
        _status.Properties.Items.AddRange(Enum.GetNames<MasaDurumu>());
        layout.Controls.Add(edit, 1, 0);
        Body.Controls.Add(layout);
    }

    private static Panel Stacked(string label, Control editor, int top)
    {
        var panel = new Panel { Dock = DockStyle.Top, Height = 72, Padding = new Padding(0, 6, 0, 0) };
        panel.Top = top;
        editor.Dock = DockStyle.Bottom;
        editor.Height = 34;
        panel.Controls.Add(editor);
        panel.Controls.Add(Theme.Label(label, 10, true) { Dock = DockStyle.Top });
        return panel;
    }

    private void LoadTables()
    {
        _data = DataStore.Masalar;
        _tables.Controls.Clear();
        foreach (var table in _data)
        {
            var card = new SimpleButton
            {
                Text = $"{table.Ad}\n{table.Durum}\n{table.Kapasite} Kişi",
                Width = 155,
                Height = 120,
                Margin = new Padding(10),
                Tag = table,
                Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold),
                LookAndFeel = { UseDefaultLookAndFeel = false }
            };
            card.Appearance.BackColor = Theme.TableColor(table.Durum);
            card.Appearance.ForeColor = table.Durum == MasaDurumu.Rezerve ? Color.Black : Color.White;
            card.Appearance.Options.UseBackColor = true;
            card.Appearance.Options.UseForeColor = true;
            card.Click += (_, _) => SelectTable(table);
            _tables.Controls.Add(card);
        }
    }

    private void SelectTable(Masa table)
    {
        _selected = table;
        _name.Text = table.Ad;
        _capacity.Value = table.Kapasite;
        _status.SelectedItem = table.Durum.ToString();
    }

    private void SaveSelected()
    {
        if (_selected is null) return;
        _selected.Ad = _name.Text;
        _selected.Kapasite = Convert.ToInt32(_capacity.Value);
        if (Enum.TryParse<MasaDurumu>(_status.Text, out var status)) _selected.Durum = status;
        DataStore.SaveMasalar(_data);
        LoadTables();
    }
}
