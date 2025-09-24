using System;
using System.Collections.Generic;

namespace Demo1.Models;

public partial class Book
{
    public int Id { get; set; }

    public string Article { get; set; } = null!;

    public string Name { get; set; } = null!;

    public string Genre { get; set; } = null!;

    public string Description { get; set; } = null!;

    public DateOnly PublicatinDate { get; set; }

    public string State { get; set; } = null!;

    public int? Reader { get; set; }

    public virtual User? ReaderNavigation { get; set; }
}
