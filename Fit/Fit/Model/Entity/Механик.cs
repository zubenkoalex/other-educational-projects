using System;
using System.Collections.Generic;

namespace Fit.Model.Entity;

public partial class Механик
{
    public int Id { get; set; }

    public string Логин { get; set; } = null!;

    public string Пароль { get; set; } = null!;

    public string Фио { get; set; } = null!;

    public DateTime ПоследняяДатаИВремяВхода { get; set; }

    public virtual ICollection<ОказанныеУслуги> ОказанныеУслугиs { get; set; } = new List<ОказанныеУслуги>();
}
