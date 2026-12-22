using System;
using System.Collections.Generic;
using System.Text;
using ToDo.Core.Models;

namespace ToDo.Core.Data;

public interface ITaskRepository
{
    Task InitializeAsync(CancellationToken ct = default);
    Task<IReadOnlyList<TaskItem>> GetAllAsync(CancellationToken ct = default);
    Task<TaskItem> AddAsync(string title, CancellationToken ct = default);
    Task SetCompletedAsync(long id, bool IsCompleted, CancellationToken ct = default);
    Task DeleteAsync(long id, CancellationToken ct = default);
}
