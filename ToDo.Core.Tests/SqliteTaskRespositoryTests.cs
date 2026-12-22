using System;
using System.Collections.Generic;
using System.Reflection.Emit;
using System.Text;
using Microsoft.Data.Sqlite;
using ToDo.Core.Data;
using Xunit;

namespace ToDo.Core.Tests;

public sealed class SqliteTaskRespositoryTests : IAsyncLifetime
{
    private readonly string _path = Path.Combine(Path.GetTempPath(), $"{Guid.NewGuid()}.db");
    private readonly SqliteTaskRepository _repository;

    public SqliteTaskRespositoryTests() => _repository = new(_path);

    private static CancellationToken Ct => TestContext.Current.CancellationToken;

    public async ValueTask InitializeAsync() => await _repository.InitializeAsync(Ct);

    public ValueTask DisposeAsync()
    {
        SqliteConnection.ClearAllPools();
        File.Delete(_path);
        return ValueTask.CompletedTask;
    }

    [Fact]
    public async Task AddAsync_TrimsAndPersistsTask()
    {
        await _repository.AddAsync("  Buy milk  ", Ct);

        var task = Assert.Single(await _repository.GetAllAsync(Ct));
        Assert.Equal("Buy milk", task.Title);
        Assert.False(task.IsCompleted);
    }

    [Fact]
    public async Task AddAsync_RejectsBlankTitle() =>
        await Assert.ThrowsAsync<ArgumentException>(() => _repository.AddAsync("  ", Ct));

    [Fact]
    public async Task SetCompletedAsync_UpdatesTask()
    {
        var added = await _repository.AddAsync("Buy milk", Ct);

        await _repository.SetCompletedAsync(added.Id, true, Ct);

        Assert.True(Assert.Single(await _repository.GetAllAsync(Ct)).IsCompleted);
    }

    [Fact]
    public async Task DeleteAsync_RemovesTask()
    {
        var added = await _repository.AddAsync("Buy milk", Ct);

        await _repository.DeleteAsync(added.Id, Ct);

        Assert.Empty(await _repository.GetAllAsync(Ct));
    }
}
