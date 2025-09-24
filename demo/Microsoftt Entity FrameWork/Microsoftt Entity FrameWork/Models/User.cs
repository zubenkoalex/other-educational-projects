namespace Microsoftt_Entity_FrameWork.Models;

public partial class User
{
    public int Id { get; set; }

    public string Login { get; set; } = null!;

    public string Password { get; set; } = null!;

    public DateOnly RegistrarionDate { get; set; }

    public string Fio { get; set; } = null!;

    public string PhoneNumber { get; set; } = null!;

    public virtual ICollection<Bid> Bids { get; set; } = new List<Bid>();
    
}
