using System;
using System.Collections.Generic;

namespace Fit.Model.Entity;

public partial class МаркаАвтомобиля
{
    public int Id { get; set; }

    public string НазваниеКомпании { get; set; } = null!;

    public string Адрес { get; set; } = null!;

    public string СтранаПроизводителя { get; set; } = null!;

    public virtual ICollection<АвтоКлиента> АвтоКлиентаs { get; set; } = new List<АвтоКлиента>();
}
