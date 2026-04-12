using System.ComponentModel.DataAnnotations.Schema;

namespace MCCAD.Models;

public class Membership
{
    public int Id { get; set; }
    [ForeignKey(nameof(User))]
    public int UserId { get; set; }
    public virtual User User { get; set; }
    [ForeignKey(nameof(Team))]
    public int TeamId { get; set; }
    public virtual Team Team { get; set; }
}