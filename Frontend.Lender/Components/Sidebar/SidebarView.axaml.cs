using Avalonia;
using Avalonia.Controls;
using Avalonia.Media;

namespace FrontendLender.Components.Sidebar;

public partial class SidebarView : UserControl
{
    public static readonly StyledProperty<string?> ActiveTabProperty =
        AvaloniaProperty.Register<SidebarView, string?>(nameof(ActiveTab));

    public string? ActiveTab
    {
        get => GetValue(ActiveTabProperty);
        set => SetValue(ActiveTabProperty, value);
    }

    public SidebarView()
    {
        InitializeComponent();
    }

    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);

        if (change.Property == ActiveTabProperty)
        {
            Markeer(DashboardButton, "Dashboard");
            Markeer(LeningenButton, "Leningen");
            Markeer(ItemsButton, "Items");
            Markeer(ProfielButton, "Profiel");
        }
    }

    private void Markeer(Button button, string tab)
    {
        bool actief = ActiveTab == tab;

        button.Background = actief ? Kleur("Primary") : Brushes.Transparent;
        button.Foreground = actief ? Kleur("Accent") : Kleur("TextPrimary");
    }

    private static IBrush Kleur(string key)
    {
        return (IBrush)Application.Current!.FindResource(key)!;
    }
}