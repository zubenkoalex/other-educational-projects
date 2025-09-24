using System;
using System.Collections.Generic;

namespace Ex.Models;

public partial class Inventory
{
    public int Id { get; set; }

    public string? InvNum { get; set; }

    public string? Name { get; set; }

    public string? Type { get; set; }

    public string? Descritpion { get; set; }

    public DateOnly? PubDate { get; set; }

    public string? State { get; set; }

    public int? Reader { get; set; }

    public virtual User? ReaderNavigation { get; set; }
}
