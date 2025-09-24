using Microsoftt_Entity_FrameWork.Models;

namespace Microsoftt_Entity_FrameWork;

public partial class Bid
{
    public int Id { get; set; }

    public string Article { get; set; } = null!;

    public string ShortDescription { get; set; } = null!;

    public string Type { get; set; } = null!;

    public string Description { get; set; } = null!;

    public DateOnly DateAdded { get; set; }

    public Status Status { get; set; }

    public int? UserId { get; set; }

    public virtual User? User { get; set; }
}
