using System;
using System.Collections.Generic;

namespace Ex.Models;

public partial class User
{
    public int Id { get; set; }

    public string? Login { get; set; }

    public string? Password { get; set; }

    public DateOnly? RegDate { get; set; }

    public string? Surname { get; set; }

    public string? Name { get; set; }

    public string? Phone { get; set; }

    public int? Role { get; set; }

    public virtual ICollection<Inventory> Inventories { get; set; } = new List<Inventory>();

    public virtual Role? RoleNavigation { get; set; }
}
