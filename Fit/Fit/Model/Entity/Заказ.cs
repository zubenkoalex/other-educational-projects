using System;
using System.Collections.Generic;

namespace Fit.Model.Entity;

public partial class Заказ
{
    public int Id { get; set; }

    public int IdКлиента { get; set; }

    public string СтатусЗаказа { get; set; } = null!;

    public DateTime ДатаСоздания { get; set; }

    public int ВремяВыполнения { get; set; }

    public virtual Клиент IdКлиентаNavigation { get; set; } = null!;
}
