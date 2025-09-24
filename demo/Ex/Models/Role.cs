using System;
using System.Collections.Generic;

namespace Ex.Models;

public partial class Role
{
    public int Id { get; set; }

    public string? Name { get; set; }

    public string? AccessRights { get; set; }

    public virtual ICollection<User> Users { get; set; } = new List<User>();
}
