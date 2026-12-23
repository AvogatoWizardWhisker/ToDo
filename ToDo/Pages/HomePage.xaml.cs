using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Input;
using Microsoft.UI.Xaml.Media.Animation;
using ToDo.Core.Models;
using ToDo.Core.ViewModels;
using Windows.System;

namespace ToDo.Pages;

public sealed partial class HomePage : Page
{
    public HomeViewModel ViewModel { get; } = new(AppServices.Tasks);

    public HomePage()
    {
        InitializeComponent();
        Loaded += async (_, _) => await ViewModel.LoadCommand.ExecuteAsync(null);
    }

    private async void NewTask_KeyDown(object sender, KeyRoutedEventArgs e)
    {
        if (e.Key == VirtualKey.Enter && ViewModel.AddTaskCommand.CanExecute(null))
            await ViewModel.AddTaskCommand.ExecuteAsync(null);
    }

    private async void Completed_Click(object sender, RoutedEventArgs e)
    {
        var task = (TaskItem)((CheckBox)sender).Tag;
        await ViewModel.ToggleCompletedCommand.ExecuteAsync(task);
    }

    private async void Delete_Click(object sender, RoutedEventArgs e)
    {
        var task = (TaskItem)((Button)sender).Tag;
        await ViewModel.DeleteTaskCommand.ExecuteAsync(task);
    }
}
