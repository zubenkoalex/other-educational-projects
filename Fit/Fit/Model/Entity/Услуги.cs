using System;
using System.Collections.Generic;

namespace Fit.Model.Entity;

public partial class Услуги
{
    public int Id { get; set; }

    public string Наименование { get; set; } = null!;

    public int Стоимость { get; set; }

    public string СрокВыполнения { get; set; } = null!;

    public string Описание { get; set; } = null!;

    public virtual ICollection<ОказанныеУслуги> ОказанныеУслугиs { get; set; } = new List<ОказанныеУслуги>();
}
