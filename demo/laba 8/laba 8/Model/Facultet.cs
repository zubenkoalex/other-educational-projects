using System;
using System.Collections.Generic;

namespace laba_8;

public partial class Facultet
{
    public int Id { get; set; }

    public string TitleFacult { get; set; } = null!;

    public string DescriptionFacult { get; set; } = null!;

    public int? SpecialId { get; set; }

    public virtual Special? Special { get; set; }

    public virtual ICollection<Univer> Univers { get; set; } = new List<Univer>();
}
