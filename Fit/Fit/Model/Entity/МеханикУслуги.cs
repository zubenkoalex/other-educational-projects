using System;
using System.Collections.Generic;

namespace Fit.Model.Entity;

public partial class МеханикУслуги
{
    public int IdМеханика { get; set; }

    public int IdУслуги { get; set; }

    public virtual Механик IdМеханикаNavigation { get; set; } = null!;

    public virtual Услуги IdУслугиNavigation { get; set; } = null!;
}
