using System;
using System.Collections.Generic;

namespace Fit.Model.Entity;

public partial class ОказанныеУслуги
{
    public long Id { get; set; }

    public int IdУслуги { get; set; }

    public int IdМеханика { get; set; }

    public DateTime ДатаПоступления { get; set; }

    public DateTime ДатаВыполнения { get; set; }

    public virtual Механик IdМеханикаNavigation { get; set; } = null!;

    public virtual Услуги IdУслугиNavigation { get; set; } = null!;
}
