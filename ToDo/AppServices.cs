using System;
using System.Collections.Generic;
using System.Text;
using ToDo.Core.Data;

namespace ToDo;

internal static class AppServices
{
    public static ITaskRepository Tasks { get; } = CreateTaskRepository();

    private static SqliteTaskRepository CreateTaskRepository()
    {
        var folder = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "ToDo");
        Directory.CreateDirectory(folder);
        return new SqliteTaskRepository(Path.Combine(folder, "tasks.db"));
    }
}
