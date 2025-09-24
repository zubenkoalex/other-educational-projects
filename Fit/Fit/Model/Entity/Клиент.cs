using System;
using System.Collections.Generic;

namespace Fit.Model.Entity;

public partial class Клиент
{
    public int Id { get; set; }

    public string Логин { get; set; } = null!;

    public string Пароль { get; set; } = null!;

    public string Фио { get; set; } = null!;

    public DateOnly ДатаРождения { get; set; }

    public string НомерАвтомобиля { get; set; } = null!;

    public string Телефон { get; set; } = null!;

    public string Email { get; set; } = null!;

    public int НомерСтраховогоПолиса { get; set; }

    public int IdМаркиАвтомобиля { get; set; }

    public virtual ICollection<АвтоКлиента> АвтоКлиентаs { get; set; } = new List<АвтоКлиента>();

    public virtual ICollection<Заказ> Заказs { get; set; } = new List<Заказ>();
}
