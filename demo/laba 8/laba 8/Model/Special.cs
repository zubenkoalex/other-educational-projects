using System;
using System.Collections.Generic;

namespace laba_8;

public partial class Special
{
    public int Id { get; set; }

    public string TitleSpecial { get; set; } = null!;

    public string DescriptionSpecial { get; set; } = null!;

    public int? GrooupId { get; set; }

    public int? PredmetId { get; set; }

    public virtual ICollection<Facultet> Facultets { get; set; } = new List<Facultet>();

    public virtual Grooup? Grooup { get; set; }

    public virtual Predmet? Predmet { get; set; }
}
