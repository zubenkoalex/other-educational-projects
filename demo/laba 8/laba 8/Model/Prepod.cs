using System;
using System.Collections.Generic;

namespace laba_8;

public partial class Prepod
{
    public int Id { get; set; }

    public string Fio { get; set; } = null!;

    public string Auditoria { get; set; } = null!;

    public virtual ICollection<Predmet> Predmets { get; set; } = new List<Predmet>();
}
