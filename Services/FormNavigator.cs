using OliveBranchBakes.Forms;

namespace OliveBranchBakes.Services;

/// <summary>
/// Keeps one prototype instance of each screen and switches between them.
/// This is navigation scaffolding, not business logic.
/// </summary>
public static class FormNavigator
{
    private static readonly Dictionary<Type, Form> Screens = new();

    public static void Register(Form form) => Screens[form.GetType()] = form;

    public static void Show<T>() where T : Form, new()
    {
        Form screen;
        if (!Screens.TryGetValue(typeof(T), out Form? existing) || existing is null || existing.IsDisposed)
        {
            screen = new T();
            Screens[typeof(T)] = screen;
        }
        else
        {
            screen = existing;
        }

        foreach (Form openForm in Application.OpenForms)
        {
            if (!ReferenceEquals(openForm, screen))
                openForm.Hide();
        }

        if (!screen.Visible)
            screen.Show();

        screen.WindowState = FormWindowState.Normal;
        screen.BringToFront();
        screen.Activate();
    }
}
