using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Runtime.InteropServices;
using System.Text;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using ToDo.Core.Data;
using ToDo.Core.Models;

namespace ToDo.Core.ViewModels;

public partial class HomeViewModel(ITaskRepository repository) : ObservableObject
{
    public ObservableCollection<TaskItem> Tasks { get; } = [];

    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(AddTaskCommand))]
    public partial string NewTaskTitle { get; set; } = string.Empty;

    private bool CanAddTask => !string.IsNullOrWhiteSpace(NewTaskTitle);

    [RelayCommand]
    private async Task LoadAsync(CancellationToken ct)
    {
        await repository.InitializeAsync(ct);
        var tasks = await repository.GetAllAsync(ct);

        Tasks.Clear();
        foreach (var task in tasks)
            Tasks.Add(task);
    }

    [RelayCommand(CanExecute = nameof(CanAddTask))]
    private async Task AddTaskAsync()
    {
        Tasks.Add(await repository.AddAsync(NewTaskTitle));
        NewTaskTitle = string.Empty;
    }

    [RelayCommand]
    private async Task ToggleCompletedAsync(TaskItem task)
    {
        var isCompleted = !task.IsCompleted;
        await repository.SetCompletedAsync(task.Id, isCompleted);
        task.IsCompleted = isCompleted;
    }

    [RelayCommand]
    private async Task DeleteTaskAsync(TaskItem task)
    {
        await repository.DeleteAsync(task.Id);
        Tasks.Remove(task);
    }
}
