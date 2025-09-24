using System;
using System.Collections.Generic;

namespace paul_4_enn.Models;

public partial class Bid
{
    public int Id { get; set; }

    public DateOnly DateAdds { get; set; }

    public string TypeAuto { get; set; } = null!;

    public string ModelAuto { get; set; } = null!;

    public string Descriptions { get; set; } = null!;

    public string Status { get; set; } = null!;

    public int? ClientId { get; set; }

    public virtual Client? Client { get; set; }
}
