using System;
using System.Collections.Generic;

namespace demo2.Model;

public partial class Inventory
{
    public int Id { get; set; }

    public string Name { get; set; } = null!;

    public string InventoryNumber { get; set; } = null!;

    public string Type { get; set; } = null!;

    public string Descriptions { get; set; } = null!;

    public DateOnly PublicationDate { get; set; }

    public string State { get; set; } = null!;

    public int? Reader { get; set; }

    public virtual User? ReaderNavigation { get; set; }
}
