using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.Data.Sqlite;
using ToDo.Core.Models;

namespace ToDo.Core.Data;

public sealed class SqliteTaskRepository(string databasePath) : ITaskRepository
{
    private readonly string _connectionString =
        new SqliteConnectionStringBuilder { DataSource = databasePath }.ToString();

    public async Task InitializeAsync(CancellationToken ct = default)
    {
        await using var db = await OpenAsync(ct);
        await using var command = db.CreateCommand();
        command.CommandText = """
            CREATE TABLE IF NOT EXISTS Tasks (
                id INTEGER PRIMARY KEY AUTOINCREMENT,
                Title TEXT NOT NULL,
                IsCompleted INTEGER NOT NULL DEFAULT 0
            );
            """;
        await command.ExecuteNonQueryAsync(ct);
    }

    public async Task<IReadOnlyList<TaskItem>> GetAllAsync(CancellationToken ct = default)
    {
        await using var db = await OpenAsync(ct);
        await using var command = db.CreateCommand();
        command.CommandText = "SELECT Id, Title, IsCompleted FROM Tasks ORDER BY Id;";
        await using var reader = await command.ExecuteReaderAsync(ct);

        var tasks = new List<TaskItem>();
        while (await reader.ReadAsync(ct))
        {
            tasks.Add(new TaskItem
            {
                Id = reader.GetInt64(0),
                Title = reader.GetString(1),
                IsCompleted = reader.GetBoolean(2),
            });
        }
        return tasks;
    }

    public async Task<TaskItem> AddAsync(string title, CancellationToken ct = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(title);
        title = title.Trim();

        await using var db = await OpenAsync(ct);
        await using var command = db.CreateCommand();
        command.CommandText = "INSERT INTO Tasks (Title) VALUES ($title) RETURNING Id;";
        command.Parameters.AddWithValue("$title", title);
        var id = (long)(await command.ExecuteScalarAsync(ct))!;

        return new TaskItem { Id = id, Title = title };
    }

    public Task SetCompletedAsync(long id, bool isCompleted, CancellationToken ct = default) =>
        ExecuteAsync("UPDATE Tasks SET IsCompleted = $completed WHERE Id = $id;", ct, ("$completed", isCompleted), ("$id", id));

    public Task DeleteAsync(long id, CancellationToken ct = default) =>
        ExecuteAsync("DELETE FROM Tasks WHERE Id = $id;", ct, ("$id", id));

    private async Task ExecuteAsync(
        string sql, CancellationToken ct, params (string Name, object Value)[] parameters)
    {
        await using var db = await OpenAsync(ct);
        await using var command = db.CreateCommand();
        command.CommandText = sql;
        foreach (var (name, value) in parameters) 
        command.Parameters.AddWithValue(name, value);
        await command.ExecuteNonQueryAsync(ct);
    }

    private async Task<SqliteConnection> OpenAsync(CancellationToken ct)
    {
        var db = new SqliteConnection(_connectionString);
        await db.OpenAsync(ct);
        return db;
    }
}
