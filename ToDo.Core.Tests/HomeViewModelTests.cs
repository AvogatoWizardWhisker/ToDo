using System;
using System.Collections.Generic;
using System.IO.Pipes;
using System.Text;
using Microsoft.Data.Sqlite;
using ToDo.Core.Data;
using ToDo.Core.ViewModels;
using Xunit;

namespace ToDo.Core.Tests;

public sealed class HomeViewModelTests : IAsyncLifetime
{
    private readonly string _path = Path.Combine(Path.GetTempPath(), $"{Guid.NewGuid()}.db");

    private readonly SqliteTaskRepository _repository;
    private readonly HomeViewModel _viewModel;

    public HomeViewModelTests()
    {
        _repository = new(_path);
        _viewModel = new(_repository);
    }

    private static CancellationToken Ct => TestContext.Current.CancellationToken;

    public async ValueTask InitializeAsync() => await _viewModel.LoadCommand.ExecuteAsync(null);

    public ValueTask DisposeAsync()
    {
        SqliteConnection.ClearAllPools();
        File.Delete(_path);
        return ValueTask.CompletedTask;
    }

    private async Task AddAsync(string title)
    {
        _viewModel.NewTaskTitle = title;
        await _viewModel.AddTaskCommand.ExecuteAsync(null);
    }

    [Fact]
    public async Task AddTask_AddsToListAndClearsInput()
    {
        await AddAsync("Buy milk");

        Assert.Equal("Buy milk", Assert.Single(_viewModel.Tasks).Title);
        Assert.Empty(_viewModel.NewTaskTitle);
    }

    [Fact]
    public void AddTask_IsDisabledForBlankiItle()
    {
        _viewModel.NewTaskTitle = "  ";

        Assert.False(_viewModel.AddTaskCommand.CanExecute(null));
    }

    [Fact]
    public async Task ToggleCompleted_PersistsNewState()
    {
        await AddAsync("Buy milk");

        await _viewModel.ToggleCompletedCommand.ExecuteAsync(_viewModel.Tasks[0]);

        Assert.True(Assert.Single(await _repository.GetAllAsync(Ct)).IsCompleted);
    }

    [Fact]
    public async Task DeleteTask_RemovesFromListAndDatabase()
    {
        await AddAsync("Buy milk");

        await _viewModel.DeleteTaskCommand.ExecuteAsync(_viewModel.Tasks[0]);

        Assert.Empty(_viewModel.Tasks);
        Assert.Empty(await _repository.GetAllAsync(Ct));
    }
}
