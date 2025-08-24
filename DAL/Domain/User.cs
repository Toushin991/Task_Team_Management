using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace DAL.Domain;

public partial class User
{
    public int Id { get; set; }

    public string FullName { get; set; } = null!;

    public string Email { get; set; } = null!;

    public string Role { get; set; } = null!;

    public byte[] PasswordHash { get; set; } = null!;

    public byte[] PasswordSalt { get; set; } = null!;
    [JsonIgnore]
    public virtual ICollection<Task> TaskAssignedToUsers { get; set; }
    [JsonIgnore]
    public virtual ICollection<Task> TaskCreatedyUsers { get; set; }
}
