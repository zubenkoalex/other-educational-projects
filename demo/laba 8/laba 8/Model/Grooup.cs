using System;
using System.Collections.Generic;

namespace laba_8;

public partial class Grooup
{
    public int Id { get; set; }

    public string NumberGroup { get; set; } = null!;

    public int? StudentId { get; set; }

    public virtual ICollection<Special> Specials { get; set; } = new List<Special>();

    public virtual Student? Student { get; set; }
}
