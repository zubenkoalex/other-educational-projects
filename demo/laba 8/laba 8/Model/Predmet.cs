using System;
using System.Collections.Generic;

namespace laba_8;

public partial class Predmet
{
    public int Id { get; set; }

    public string TitlePred { get; set; } = null!;

    public string DescriptionPredm { get; set; } = null!;

    public int CountHours { get; set; }

    public int PrepodId { get; set; }

    public virtual Prepod Prepod { get; set; } = null!;

    public virtual ICollection<Special> Specials { get; set; } = new List<Special>();
}
