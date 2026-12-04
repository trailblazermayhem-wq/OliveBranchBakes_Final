namespace OliveBranchBakes.Services;

/// <summary>
/// Shared visual theme for the Olive Branch Bakes Phase 2 prototypes.
/// This class contains presentation helpers only; no business logic is implemented.
/// </summary>
public static class BakeryTheme
{
    public static readonly Color Cream = Color.FromArgb(250, 246, 235);
    public static readonly Color OliveGreen = Color.FromArgb(93, 107, 65);
    public static readonly Color WarmBrown = Color.FromArgb(91, 62, 46);
    public static readonly Color HoneyGold = Color.FromArgb(214, 166, 73);
    public static readonly Color SeasonalSage = Color.FromArgb(210, 220, 194);
    public static readonly Color SoftWhite = Color.FromArgb(255, 253, 248);

    public static void Apply(Form form)
    {
        form.BackColor = Cream;
        form.ForeColor = WarmBrown;
        form.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point);
        form.MinimumSize = new Size(760, 560);
        form.StartPosition = FormStartPosition.CenterScreen;

        ApplyToControls(form.Controls);
    }

    private static void ApplyToControls(Control.ControlCollection controls)
    {
        foreach (Control control in controls)
        {
            if (control is Button button)
            {
                button.FlatStyle = FlatStyle.Flat;
                button.FlatAppearance.BorderSize = 0;
                button.BackColor = OliveGreen;
                button.ForeColor = Color.White;
                button.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point);
                button.MinimumSize = new Size(110, 42);
                button.Cursor = Cursors.Hand;
            }
            else if (control is TextBox textBox)
            {
                textBox.BackColor = SoftWhite;
                textBox.ForeColor = WarmBrown;
                textBox.Font = new Font("Segoe UI", 11F, FontStyle.Regular, GraphicsUnit.Point);
            }
            else if (control is ComboBox comboBox)
            {
                comboBox.BackColor = SoftWhite;
                comboBox.ForeColor = WarmBrown;
                comboBox.Font = new Font("Segoe UI", 11F, FontStyle.Regular, GraphicsUnit.Point);
                comboBox.DropDownStyle = ComboBoxStyle.DropDownList;
            }
            else if (control is Label label)
            {
                label.ForeColor = WarmBrown;
                if (label.Tag?.ToString() == "heading")
                {
                    label.Font = new Font("Georgia", 19F, FontStyle.Bold, GraphicsUnit.Point);
                    label.ForeColor = OliveGreen;
                }
            }

            if (control.HasChildren)
                ApplyToControls(control.Controls);
        }
    }
}
