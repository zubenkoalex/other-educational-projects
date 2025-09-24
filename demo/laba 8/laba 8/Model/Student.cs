using System;
using System.Collections.Generic;

namespace laba_8;

public partial class Student
{
    public int Id { get; set; }

    public string Fio { get; set; } = null!;

    public string NumberTicket { get; set; } = null!;

    public virtual ICollection<Grooup> Grooups { get; set; } = new List<Grooup>();
}
