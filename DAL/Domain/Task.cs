using System;
using System.Collections.Generic;

namespace DAL.Domain;

public partial class Task
{
    public int Id { get; set; }

    public string Title { get; set; } = null!;

    public string Description { get; set; } = null!;

    public string Status { get; set; } = null!;

    public int AssignedToUserId { get; set; }

    public int CreatedyUserId { get; set; }

    public int TeamId { get; set; }

    public DateOnly DueDate { get; set; }

    public virtual User AssignedToUser { get; set; } = null!;

    public virtual User CreatedyUser { get; set; } = null!;

    public virtual Team Team { get; set; } = null!;
}
