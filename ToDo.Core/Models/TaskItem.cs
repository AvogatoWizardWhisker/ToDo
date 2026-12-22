using System;
using System.Collections.Generic;
using System.Text;

namespace ToDo.Core.Models;

public sealed class TaskItem
{
    public long Id { get; set; }
    public required string Title { get; set; }
    public bool IsCompleted { get; set; }
}
