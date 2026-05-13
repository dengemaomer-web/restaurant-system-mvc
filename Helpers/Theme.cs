using DevExpress.Utils;
using DevExpress.XtraEditors;
using DevExpress.XtraGrid.Views.Grid;
using System.Drawing.Drawing2D;
using RestaurantSystemMvc.Models;

namespace RestaurantSystemMvc.Helpers;

public static class Theme
{
    public static readonly Color Background = ColorTranslator.FromHtml("#1E1E1E");
    public static readonly Color Card = ColorTranslator.FromHtml("#2A2A2A");
    public static readonly Color Accent = ColorTranslator.FromHtml("#C00000");
    public static readonly Color AccentHover = ColorTranslator.FromHtml("#E53935");
    public static readonly Color Text = Color.White;
    public static readonly Color Muted = Color.Gainsboro;
    public static readonly Font BaseFont = new("Segoe UI", 10F);
    public static readonly Font TitleFont = new("Segoe UI Semibold", 18F, FontStyle.Bold);

    public static Color TableColor(MasaDurumu status) => status switch
    {
        MasaDurumu.Bos => ColorTranslator.FromHtml("#28A745"),
        MasaDurumu.Dolu => ColorTranslator.FromHtml("#C00000"),
        MasaDurumu.Rezerve => ColorTranslator.FromHtml("#FFC107"),
        _ => Accent
    };

    public static Color OrderColor(SiparisDurumu status) => status switch
    {
        SiparisDurumu.Hazirlaniyor => ColorTranslator.FromHtml("#FF9800"),
        SiparisDurumu.Hazir => ColorTranslator.FromHtml("#7ED957"),
        SiparisDurumu.TeslimEdildi => ColorTranslator.FromHtml("#7A7A7A"),
        _ => Accent
    };

    public static void ApplyForm(Form form)
    {
        form.BackColor = Background;
        form.ForeColor = Text;
        form.Font = BaseFont;
        form.FormBorderStyle = FormBorderStyle.FixedSingle;
        form.MaximizeBox = false;
        form.StartPosition = FormStartPosition.CenterScreen;
        typeof(Control).GetProperty("DoubleBuffered", System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic)?.SetValue(form, true, null);
    }

    public static GroupControl CardGroup(string title)
    {
        var group = new GroupControl
        {
            Text = title,
            BackColor = Card,
            BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder,
            Padding = new Padding(12),
            AppearanceCaption = { Font = new Font("Segoe UI Semibold", 11F, FontStyle.Bold), ForeColor = Text },
            Appearance = { BackColor = Card, ForeColor = Text }
        };
        return group;
    }

    public static SimpleButton Button(string text, string icon = "")
    {
        var button = new SimpleButton
        {
            Text = string.IsNullOrWhiteSpace(icon) ? text : $"{icon}  {text}",
            Height = 56,
            Font = new Font("Segoe UI Semibold", 11F, FontStyle.Bold),
            ForeColor = Text,
            LookAndFeel = { UseDefaultLookAndFeel = false, Style = DevExpress.LookAndFeel.LookAndFeelStyle.Flat }
        };
        button.Appearance.BackColor = Accent;
        button.Appearance.ForeColor = Text;
        button.Appearance.Options.UseBackColor = true;
        button.Appearance.Options.UseForeColor = true;
        button.AppearanceHovered.BackColor = AccentHover;
        button.AppearanceHovered.Options.UseBackColor = true;
        return button;
    }

    public static LabelControl Label(string text, int size = 10, bool bold = false)
    {
        return new LabelControl
        {
            Text = text,
            ForeColor = Text,
            Font = new Font("Segoe UI", size, bold ? FontStyle.Bold : FontStyle.Regular)
        };
    }

    public static void StyleGrid(GridView view)
    {
        view.OptionsView.ShowGroupPanel = false;
        view.OptionsBehavior.Editable = false;
        view.OptionsView.EnableAppearanceEvenRow = true;
        view.OptionsView.EnableAppearanceOddRow = true;
        view.OptionsView.RowAutoHeight = true;
        view.OptionsSelection.EnableAppearanceFocusedCell = false;
        view.FocusRectStyle = DevExpress.XtraGrid.Views.Grid.DrawFocusRectStyle.None;
        view.RowHeight = 34;
        view.Appearance.HeaderPanel.BackColor = Accent;
        view.Appearance.HeaderPanel.ForeColor = Text;
        view.Appearance.HeaderPanel.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold);
        view.Appearance.Row.BackColor = ColorTranslator.FromHtml("#303030");
        view.Appearance.Row.ForeColor = Text;
        view.Appearance.EvenRow.BackColor = ColorTranslator.FromHtml("#262626");
        view.Appearance.OddRow.BackColor = ColorTranslator.FromHtml("#303030");
        view.Appearance.FocusedRow.BackColor = ColorTranslator.FromHtml("#3A1F1F");
        view.Appearance.HorzLine.BackColor = ColorTranslator.FromHtml("#3A3A3A");
        view.Appearance.VertLine.BackColor = ColorTranslator.FromHtml("#3A3A3A");
    }
}

public sealed class GradientPanel : Panel
{
    protected override void OnPaint(PaintEventArgs e)
    {
        using var brush = new LinearGradientBrush(ClientRectangle, ColorTranslator.FromHtml("#7A0000"), Theme.Accent, LinearGradientMode.Horizontal);
        e.Graphics.FillRectangle(brush, ClientRectangle);
        base.OnPaint(e);
    }
}
