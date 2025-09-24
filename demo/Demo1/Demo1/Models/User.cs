using System;
using System.Collections.Generic;

namespace Demo1.Models;

public partial class User
{
    public int Id { get; set; }

    public string Login { get; set; } = null!;

    public string Password { get; set; } = null!;

    public DateOnly RegistrationDate { get; set; }

    public string Surname { get; set; } = null!;

    public string Name { get; set; } = null!;

    public string Phone { get; set; } = null!;

    public int RolesId { get; set; }

    public virtual ICollection<Book> Books { get; set; } = new List<Book>();

    public virtual Role Roles { get; set; } = null!;
}
