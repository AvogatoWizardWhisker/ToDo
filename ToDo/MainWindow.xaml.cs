using Microsoft.UI.Windowing;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Navigation;
using ToDo.Pages;

namespace ToDo;

public sealed partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();

        ExtendsContentIntoTitleBar = true;
        SetTitleBar(AppTitleBar);
        AppWindow.TitleBar.PreferredHeightOption = TitleBarHeightOption.Tall;
        AppWindow.SetIcon("Assets/AppIcon.ico");
    }

    private void TitleBar_PaneToggleRequested(TitleBar sender, object args)
    {
        NavView.IsPaneOpen = !NavView.IsPaneOpen;
    }

    private void TitleBar_BackRequested(TitleBar sender, object args)
    {
        NavFrame.GoBack();
    }

    private void NavView_SelectionChanged(NavigationView sender, NavigationViewSelectionChangedEventArgs args)
    {
        if (args.IsSettingsSelected)
        {
            NavigateTo(typeof(SettingsPage));
        }
        else if (args.SelectedItem is NavigationViewItem item)
        {
            NavigateTo(item.Tag switch
            {
                "home" => typeof(HomePage),
                "about" => typeof(AboutPage),
                _ => throw new InvalidOperationException($"Unknown navigation item tag: {item.Tag}")
            });
        }
    }

    private void NavigateTo(Type page)
    {
        // Skip if already there, such as when Back updates the selection.
        if (NavFrame.CurrentSourcePageType != page)
            NavFrame.Navigate(page);
    }

    private void NavFrame_Navigated(object sender, NavigationEventArgs e)
    {
        if (e.SourcePageType == typeof(HomePage))
            NavView.SelectedItem = HomeItem;
        else if (e.SourcePageType == typeof(AboutPage))
            NavView.SelectedItem = AboutItem;
        else if (e.SourcePageType == typeof(SettingsPage))
            NavView.SelectedItem = NavView.SettingsItem;
    }
}
