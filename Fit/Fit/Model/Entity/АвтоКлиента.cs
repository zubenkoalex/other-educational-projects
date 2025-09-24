using System;
using System.Collections.Generic;

namespace Fit.Model.Entity;

public partial class АвтоКлиента
{
    public int Id { get; set; }

    public int IdКлиента { get; set; }

    public int IdМаркиАвтомобиля { get; set; }

    public virtual Клиент IdКлиентаNavigation { get; set; } = null!;

    public virtual МаркаАвтомобиля IdМаркиАвтомобиляNavigation { get; set; } = null!;
}
