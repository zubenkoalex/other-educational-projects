using System;
using System.Collections.Generic;

namespace laba_8;

public partial class Univer
{
    public int Id { get; set; }

    public string NameUniver { get; set; } = null!;

    public string City { get; set; } = null!;

    public int? FacultId { get; set; }

    public virtual Facultet? Facult { get; set; }
}
