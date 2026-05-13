using DevExpress.XtraEditors;
using RestaurantSystemMvc.Helpers;

namespace RestaurantSystemMvc.Forms;

public abstract class BaseForm : XtraForm
{
    private readonly LabelControl _clock = Theme.Label(string.Empty, 10, true);
    private readonly System.Windows.Forms.Timer _timer = new() { Interval = 1000 };

    protected Panel Body { get; } = new() { Dock = DockStyle.Fill, Padding = new Padding(16), BackColor = Theme.Background };

    protected BaseForm(string title)
    {
        Text = title;
        Width = 1280;
        Height = 820;
        Theme.ApplyForm(this);

        var header = new GradientPanel { Dock = DockStyle.Top, Height = 60, Padding = new Padding(18, 0, 18, 0) };
        var logo = Theme.Label("🍽️", 24, true);
        logo.Dock = DockStyle.Left;
        logo.Width = 52;
        var caption = Theme.Label(title, 16, true);
        caption.Dock = DockStyle.Left;
        caption.Width = 520;
        _clock.Dock = DockStyle.Right;
        _clock.Width = 280;
        _clock.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far;
        _clock.Appearance.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Center;
        header.Controls.Add(_clock);
        header.Controls.Add(caption);
        header.Controls.Add(logo);

        Controls.Add(Body);
        Controls.Add(header);
        _timer.Tick += (_, _) => UpdateClock();
        _timer.Start();
        UpdateClock();
    }

    private void UpdateClock() => _clock.Text = DateTime.Now.ToString("dd MMMM yyyy dddd  HH:mm:ss");
}
