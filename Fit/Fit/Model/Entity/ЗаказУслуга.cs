using System;
using System.Collections.Generic;

namespace Fit.Model.Entity;

public partial class ЗаказУслуга
{
    public int IdУслуги { get; set; }

    public int IdЗаказа { get; set; }

    public string СтатусУслуги { get; set; } = null!;

    public virtual Заказ IdЗаказаNavigation { get; set; } = null!;

    public virtual Услуги IdУслугиNavigation { get; set; } = null!;
}
